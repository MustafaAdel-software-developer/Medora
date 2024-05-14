public class ServicesRepository : BaseRepository<Services>, IServicesRepository
{
    private readonly ISieveProcessor _sieveProcessor;
    private readonly IFileService _fileService;
    private readonly ICurrentUser _currentUser;
    private readonly IServiceCapabilitiesUnitOfWork _serviceCapabilitiesUnitOfWork;
    private readonly ICategoriesUnitOfWork _categoriesUnitOfWork;

    public ServicesRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor, ICurrentUser currentUser, IServiceCapabilitiesUnitOfWork serviceCapabilitiesUnitOfWork, ICategoriesUnitOfWork categoriesUnitOfWork) : base(dbContext)
    {
        _sieveProcessor = sieveProcessor;
        _currentUser = currentUser;
        _serviceCapabilitiesUnitOfWork = serviceCapabilitiesUnitOfWork;
        _categoriesUnitOfWork = categoriesUnitOfWork;
    }

    public async Task<List<ServicesForReadDto>> GetAllServices(SieveModel sieveModel, bool myServicesOnly, List<string> categoriesKeys)
    {
        var queryableServices = _table.AsNoTracking()
            .Where(s =>
            (!myServicesOnly || s.EntityId == Guid.Parse(_currentUser.GetEntityId()))
            && s.IsPublished == true
                && s.Entity.IsMaxOrdersExceeded == false
                && s.Entity.IsHidden == false
                && s.Entity.IsRenderingEnabled
                && s.Entity.IsApproved
                && s.ServiceLocations.Any(sl => sl.IsEnabled && sl.Locations.IsEnabled)
                && (s.EntityId == Guid.Parse(_currentUser.GetEntityId())
                || !s.InternalOnly));
        if (categoriesKeys != null && categoriesKeys.Any())
        {
            queryableServices = queryableServices.Where(sl => sl.serviceCategories.Distinct()
                        .Any(sc => categoriesKeys.Contains(sc.Categories.Key)));
        }

        queryableServices = ApplySieveFilters(sieveModel, queryableServices);

        var services = await queryableServices
            .Select(s => new ServicesForReadDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                CreatedAt = s.CreatedAt,
                EntityId = s.EntityId,
                MinFees = s.MinFees,
                Entity = s.Entity,
                ServiceType = s.ServiceType,
                InternalOnly = s.InternalOnly
            })
            .ToListAsync();

        return services;
    }

    private IQueryable<Services> ApplySieveFilters(SieveModel sieveModel, IQueryable<Services> queryableServices)
    {
        sieveModel.Sorts = "Name";
        if (!string.IsNullOrEmpty(sieveModel.Filters))
        {
            var searchTerms = sieveModel.Filters.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var numericFilters = new List<string>();
            var textFilters = new List<string>();
            sieveModel.Filters = "";
            foreach (var term in searchTerms)
            {
                if ((term.Any(char.IsDigit) && term.Any(char.IsLetter)) || int.TryParse(term, out _))
                    numericFilters.Add(term);
                else
                    textFilters.Add(term);
            }

            if (numericFilters.Any())
                queryableServices = queryableServices
                    .Where(s => s.ServiceBillableItems.Any(sbi => numericFilters.Contains(sbi.BillableItems.Hcpcs)));

            if (textFilters.Any())
                sieveModel.Filters = string.Join(",", textFilters.Select(t => $"(Entity.DoingBusinessAsName|Entity.Name|Name)@=*{t}"));
        }
        queryableServices = _sieveProcessor.Apply(sieveModel, queryableServices);

        return queryableServices;
    }

    public async Task<Guid> GetEntityIdByServiceId(Guid serviceId)
    {
        return await _table.AsNoTracking()
            .Where(s => s.Id == serviceId)
            .Select(s => s.EntityId)
            .FirstOrDefaultAsync();
    }

    public async Task<List<EntityServicesForReadDto>> GetEntityServicesForPracticeProfile(Guid entityId)
    => await _table
        .Where(s => s.EntityId == entityId && s.IsPublished && s.ServiceLocations.Any(sl => sl.IsEnabled && sl.Locations.IsEnabled) && (s.EntityId == Guid.Parse(_currentUser.GetEntityId())
                || !s.InternalOnly))
        .Select(s => new EntityServicesForReadDto
        {
            Id = s.Id,
            EntityId = s.EntityId,
            Name = s.Name,
            Description = s.Description,
            MinFees = s.MinFees,
            ServiceType = s.ServiceType,
        }).ToListAsync();

    public async Task<ServicesForReadDto> GetServiceData(Guid serviceId)
    {
        var service = await _table
            .Where(s => s.Id == serviceId)
            .Select(s => new ServicesForReadDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                MinFees = s.MinFees,
                EntityId = s.EntityId,
                Entity = s.Entity,
                Fees = s.Entity.Fees,
                ServiceType = s.ServiceType,
                InternalOnly = s.InternalOnly
            })
            .FirstOrDefaultAsync();
        return service;
    }

    public async Task<List<BestSellingServicesReadDto>> GetBestSellingServices(Guid entityId, int days)
    {
        DateTime startDate;

        if (days == 0)
            startDate = DateTime.MinValue;
        else
            startDate = DateTime.UtcNow.AddDays(-days);

        var bestSellingServices = await _table
            .AsNoTracking()
            .Where(s => s.EntityId == entityId && s.Orders.Any(o => o.OrderedDate >= startDate && o.Status == OrderStatus.Resulted))
            .AsSplitQuery()
            .Select(s => new BestSellingServicesReadDto
            {
                ServiceName = s.Name,
                OrdersCount = s.Orders.Count(o => o.OrderedDate >= startDate && o.Status == OrderStatus.Resulted)
            })
            .OrderByDescending(s => s.OrdersCount)
            .Take(5)
            .ToListAsync();

        return bestSellingServices;
    }

    public async Task<int> GetInProgressServices(Guid entityId, int days)
    {
        var query = _table.AsNoTracking()
    .Where(service => service.EntityId == entityId &&
                     service.Orders.Any(o => o.Status == OrderStatus.Ordered || o.Status == OrderStatus.Scheduled));

        if (days > 0)
        {
            DateTime startDate = DateTime.UtcNow.AddDays(-days);
            query = query.Where(service => service.Orders.Any(order => order.OrderedDate >= startDate));
        }

        return await query.CountAsync();
    }

    public async Task<int> NumberOfEntityServices(Guid entityId)
    => await _table
       .Where(s => s.EntityId == entityId && s.IsPublished && s.ServiceLocations.Any(sl => sl.IsEnabled && sl.Locations.IsEnabled) && (s.EntityId == Guid.Parse(_currentUser.GetEntityId())
                || !s.InternalOnly))
       .CountAsync();

    public async Task<List<LandingServicesForReadDto>> GetLandingServices(SieveModel sieveModel)
    {
        var queryableServices = _table.AsNoTracking()
            .Where(s => s.IsPublished && !s.Entity.IsMaxOrdersExceeded && !s.Entity.IsHidden &&
            s.Entity.IsRenderingEnabled && s.Entity.IsApproved && s.ServiceLocations.Any(sl => sl.IsEnabled && sl.Locations.IsEnabled) && !s.InternalOnly)
            .Select(s => new LandingServicesForReadDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                EntityId = s.EntityId,
                Entity = s.Entity,
                MinFees = s.MinFees,
                ServiceType = s.ServiceType,
            });
        queryableServices = _sieveProcessor.Apply(sieveModel, queryableServices);
        var services = await queryableServices.ToListAsync();
        return services;
    }

    public async Task<int> GetServicesCountExceptLoggedInEntity(Guid entityId)
    => await _table
            .Where(s => s.EntityId != entityId && s.Entity.IsHidden == false)
            .CountAsync();

    public async Task<int> GetFindServicesCountByFilterQuery(SieveModel sieveModel, bool myServicesOnly, List<string> categoriesKeys)
    {
        var queryableRecords = _table
            .AsNoTracking()
            .Where(s => (!myServicesOnly || s.EntityId == Guid.Parse(_currentUser.GetEntityId())) && s.IsPublished == true && s.Entity.IsMaxOrdersExceeded == false && s.Entity.IsHidden == false
            && s.Entity.IsRenderingEnabled && s.Entity.IsApproved && s.ServiceLocations.Any(sl => sl.IsEnabled && sl.Locations.IsEnabled)
            && (s.EntityId == Guid.Parse(_currentUser.GetEntityId()) || !s.InternalOnly));
        if (categoriesKeys != null && categoriesKeys.Any())
        {
            queryableRecords = queryableRecords.Where(sl => sl.serviceCategories.Distinct()
                        .Any(sc => categoriesKeys.Contains(sc.Categories.Key)));
        }
        queryableRecords = ApplySieveFilters(sieveModel, queryableRecords);
        var count = await queryableRecords.CountAsync();
        return count;
    }

    public async Task<string> GetServiceName(Guid serviceId)
    {
        return await _table.AsNoTracking().Where(s => s.Id == serviceId).Select(s => s.Name).FirstOrDefaultAsync();
    }

    public async Task<List<EntityServicesForReadDto>> GetEntityServices(Guid entityId, SieveModel sieveModel)
    {
        // Get services with necessary includes for capabilities
        var queryableServices = _table
            .AsNoTracking()
            .Where(s => s.EntityId == entityId && !s.Entity.IsHidden)
            .Include(s => s.serviceCategories)
                .ThenInclude(sc => sc.Categories)
            .Include(s => s.ServiceLocations.Where(sl => sl.IsEnabled))
                .ThenInclude(sl => sl.Locations);

        var serviceEntities = await queryableServices.ToListAsync();

        // Project to DTO with capabilities
        var services = new List<EntityServicesForReadDto>();
        
        foreach (var service in serviceEntities)
        {
            // Get service location IDs
            var serviceLocationIds = service.ServiceLocations
                .Where(sl => sl.IsEnabled)
                .Select(sl => sl.LocationId)
                .ToList();

            // Get service category keys
            var serviceCategoryKeys = service.serviceCategories?
                .Select(sc => sc.Categories?.Key)
                .Where(k => !string.IsNullOrEmpty(k))
                .ToHashSet() ?? new HashSet<string>();

            // Get capabilities that match categories and locations using ServiceCapabilities domain
            var capabilities = await _serviceCapabilitiesUnitOfWork.GetServiceCapabilitiesForService(entityId, serviceCategoryKeys, serviceLocationIds);

            services.Add(new EntityServicesForReadDto
            {
                Id = service.Id,
                Name = service.Name,
                EntityId = entityId,
                Description = service.Description,
                MinFees = service.MinFees,
                IsPublished = service.IsPublished,
                IsTemplate = service.IsTemplate,
                IsEnabled = service.IsEnabled,
                CreatedAt = service.CreatedAt,
                UpdatedAt = service.UpdatedAt,
                ServiceType = service.ServiceType,
                InternalOnly = service.InternalOnly,
                Capabilities = capabilities
            });
        }

        // Apply Sieve filtering
        var queryableResult = services.AsQueryable();
        queryableResult = _sieveProcessor.Apply(sieveModel, queryableResult);
        
        return queryableResult.ToList();
    }

    public async Task<List<Guid>> GetAllServicesIdsByEntityId(Guid entityId)
    => await _table
        .Where(s => s.EntityId == entityId)
        .Select(s => s.Id)
        .ToListAsync();

    public async Task<int> GetLandingPageServicesCountByFilterQuery(SieveModel sieveModel)
    {
        var queryableRecords = _table
            .AsNoTracking()
            .Where(s => s.IsPublished && !s.Entity.IsMaxOrdersExceeded && !s.Entity.IsHidden && s.Entity.IsRenderingEnabled && s.Entity.IsApproved && s.ServiceLocations.Any(sl => sl.IsEnabled && sl.Locations.IsEnabled) && !s.InternalOnly);
        queryableRecords = _sieveProcessor.Apply(sieveModel, queryableRecords);
        var count = await queryableRecords.CountAsync();
        return count;
    }

    public async Task<ServiceWizardForReadDto> GetServiceWizard(Guid serviceId)
     => await _table
        .Where(s => s.Id == serviceId && !s.Entity.IsHidden && s.Entity.IsRenderingEnabled)
        .Select(s => new ServiceWizardForReadDto
        {
            ServiceJson = s.ServiceJson,
            ServiceType = s.ServiceType,
            SendCheckInPass = s.SendCheckInPass,
            EntityId = s.EntityId,
            InternalOnly = s.InternalOnly,
        })
        .FirstOrDefaultAsync();

    public async Task<int> GetEntityServicesCountByEntityId(Guid entityId, SieveModel sieveModel)
    {
        var queryableRecords = _table
           .AsNoTracking()
           .Where(s => s.EntityId == entityId && !s.Entity.IsHidden);
        queryableRecords = _sieveProcessor.Apply(sieveModel, queryableRecords);
        var count = await queryableRecords.CountAsync();
        return count;
    }

    public async Task<List<ServicesForReadDto>> GetServicesByCategoryOrChild(Guid entityId, string categorykey)
    {
        var categoryIds = await _categoriesUnitOfWork.GetAllChildCategoryIds(categorykey);

        var query = _table
            .AsNoTracking()
            .Where(s => s.serviceCategories.Any(sc => categoryIds.Contains(sc.CategoryId)) && s.EntityId == entityId)
            .Select(s => new ServicesForReadDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                EntityId = s.EntityId,
                MinFees = s.MinFees,
                ServiceType = s.ServiceType,
                InternalOnly = s.InternalOnly,
                LocationIds = s.ServiceLocations.Select(sl => sl.LocationId).ToList()
            });

        return await query.ToListAsync();
    }

    public async Task<HashSet<string>> GetServiceCategoryKeysByServiceId(Guid serviceId)
    {
        var categoryKeys = await _table
            .AsNoTracking()
            .Where(s => s.Id == serviceId)
            .SelectMany(s => s.serviceCategories)
            .Select(sc => sc.Categories.Key)
            .Where(key => !string.IsNullOrEmpty(key))
            .ToListAsync();

        return categoryKeys.ToHashSet();
    }
}