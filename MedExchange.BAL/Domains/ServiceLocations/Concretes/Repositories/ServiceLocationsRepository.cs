namespace MedExchange.BAL.Domains.ServiceLocation.Concretes.Repositories;

public class ServiceLocationsRepository : BaseRepository<ServiceLocations>, IServiceLocationsRepository
{
    private readonly ISieveProcessor _sieveProcessor;
    private readonly IFileService _fileService;
    private readonly ICurrentUser _currentUser;
    private readonly IServiceCapabilitiesUnitOfWork _serviceCapabilitiesUnitOfWork;
    private readonly ICategoriesUnitOfWork _categoriesUnitOfWork;
    private readonly IEntitySavedServicesUnitOfWork _entitySavedServicesUnitOfWork;

    public ServiceLocationsRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor, IFileService fileService, ICurrentUser currentUser, IServiceCapabilitiesUnitOfWork serviceCapabilitiesUnitOfWork, ICategoriesUnitOfWork categoriesUnitOfWork, IEntitySavedServicesUnitOfWork entitySavedServicesUnitOfWork) : base(dbContext)
    {
        _sieveProcessor = sieveProcessor;
        _fileService = fileService;
        _currentUser = currentUser;
        _serviceCapabilitiesUnitOfWork = serviceCapabilitiesUnitOfWork;
        _categoriesUnitOfWork = categoriesUnitOfWork;
        _entitySavedServicesUnitOfWork = entitySavedServicesUnitOfWork;
    }

    public async Task<List<Guid>> GetLocationsIdsByServiceId(Guid serviceId)
    => await _table.Where(sl => sl.ServiceId == serviceId && sl.IsEnabled && sl.Locations.IsEnabled)
    .Select(sl => sl.LocationId)
    .ToListAsync();

    public async Task<int> GetServiceCountByStates(SieveModel sieveModel)
    {
        var queryableEntities = _table
        .AsNoTracking()
        .Where(sl => sl.Services.IsPublished && !sl.Services.Entity.IsMaxOrdersExceeded &&
        !sl.Services.Entity.IsHidden && sl.Services.Entity.IsRenderingEnabled && sl.Services.Entity.IsApproved
        && sl.IsEnabled && sl.Locations.IsEnabled)
        .Select(sl => new ServicesBySatateForReadDto
        {
            Id = sl.Services.Id,
            Name = sl.Services.Name,
            Description = sl.Services.Description,
            EntityId = sl.Services.EntityId,
            Entity = sl.Services.Entity,
            Services = sl.Services,
            State = sl.Locations.Address.State
        });
        var services = await queryableEntities
        .GroupBy(sl => new { sl.Id, sl.State })
        .Select(group => group.First())
        .ToListAsync();
        var serviceFilter = _sieveProcessor.Apply(sieveModel, services.AsQueryable());
        return serviceFilter.Count();
    }

    public async Task<Guid> GetServiceLocationIdByLocationId(Guid locationId)
    => await _table.Where(sl => sl.LocationId == locationId)
    .Select(sl => sl.Id)
    .FirstOrDefaultAsync();

    public async Task<List<ServicesBySatateForReadDto>> GetServicesLocation(SieveModel sieveModel)
    {
        var queryableServices = _table.AsNoTracking()
        .Where(sl => sl.Services.IsPublished && !sl.Services.Entity.IsMaxOrdersExceeded && !sl.Services.Entity.IsHidden
        && sl.Services.Entity.IsRenderingEnabled && sl.Services.Entity.IsApproved && sl.IsEnabled && sl.Locations.IsEnabled)
        .Select(sl => new ServicesBySatateForReadDto
        {
            Id = sl.Services.Id,
            Name = sl.Services.Name,
            Description = sl.Services.Description,
            EntityId = sl.Services.EntityId,
            Entity = sl.Services.Entity,
            Services = sl.Services,
            State = sl.Locations.Address.State
        });
        var services = await queryableServices
        .GroupBy(sl => new { sl.Id, sl.State })
        .Select(group => group.First())
        .ToListAsync();
        var servicesFilter = _sieveProcessor.Apply(sieveModel, services.AsQueryable());
        return servicesFilter.ToList();
    }

    public async Task<FilteredServicesForReadDto> GetFindServicesLocation(SieveModel sieveModel,FiltersForReadDto filtersForReadDto,Guid? entityId)
    {
        // 1. Get the base query
        var queryableServices = FindServicesQuery(filtersForReadDto, entityId)
            .Include(sl => sl.Services.Entity)
            .Include(sl => sl.Services.serviceCategories)
                .ThenInclude(sc => sc.Categories)
                    .ThenInclude(c => c.ServiceCapabilityCategories)
                        .ThenInclude(scc => scc.ServiceCapability)
                            .ThenInclude(sc => sc.ServiceCapabilityLocations)
            .GroupBy(sl => sl.ServiceId)
            .Select(group => group.First());

        var serviceEntities = await queryableServices.ToListAsync();

        // 2. Project into DTO with async processing
        var services = new List<ServicesForReadDto>();

        foreach (var sl in serviceEntities)
        {
            var service = sl.Services;

            // Get all locations for this service
            var serviceLocationIds = await GetLocationsIdsByServiceId(service.Id);

            // Get service category keys
            var serviceCategoryKeys = service.serviceCategories?
                .Select(sc => sc.Categories?.Key)
                .Where(k => !string.IsNullOrEmpty(k))
                .ToHashSet() ?? new HashSet<string>();

            // Get capabilities that match categories and locations using ServiceCapabilities domain
            var capabilities = await _serviceCapabilitiesUnitOfWork.GetServiceCapabilitiesForService(service.EntityId, serviceCategoryKeys, serviceLocationIds);

            services.Add(new ServicesForReadDto
            {
                Id = service.Id,
                Name = service.Name,
                Description = service.Description,
                EntityId = service.Entity.Id,
                Entity = service.Entity,
                Services = service,
                Locations = sl.Locations,
                EntityName = service.Entity.Name,
                DoingBusinessAsName = service.Entity.DoingBusinessAsName,
                MinFees = service.MinFees,
                ServiceType = service.ServiceType,
                InternalOnly = service.InternalOnly,
                EntityImageId = service.Entity.EntityImage,
                IsSavedService = filtersForReadDto.IsSavedService && entityId != null && entityId != Guid.Empty,
                LocationIds = serviceLocationIds,
                Capabilities = capabilities
            });
        }

        // 3. Apply filtering
        var paginationModel = new SieveModel
        {
            Page = sieveModel.Page,
            PageSize = sieveModel.PageSize
        };
        var filteredModel = new SieveModel
        {
            Filters = sieveModel.Filters,
            Sorts = sieveModel.Sorts
        };

        var servicesFilter = ApplySieveFilter(filteredModel, services.AsQueryable());
        var serviceCount = servicesFilter.Count();
        servicesFilter = _sieveProcessor.Apply(paginationModel, servicesFilter);

        // 4. enrich with images
        var servicesWithImages = await GetEntityImage(servicesFilter.ToList());

        return new FilteredServicesForReadDto()
        {
            ServicesForRead = servicesWithImages,
            Count = serviceCount
        };
    }

    private IQueryable<ServiceLocations> FindServicesQuery(FiltersForReadDto filtersForReadDto, Guid? entityId)
    {
        var userEntityId = Guid.Parse(_currentUser.GetEntityId());

        // Start with base query including ONLY the necessary relationships
        var query = _table.AsNoTracking()
            .Include(sl => sl.Services)
                .ThenInclude(s => s.ServiceBillableItems)
                .ThenInclude(sbi => sbi.BillableItems)
            .Include(sl => sl.Services)
                .ThenInclude(s => s.Entity)
            .Include(sl => sl.Locations)
                .ThenInclude(l => l.Address)
            .Where(sl =>
                sl.Services.IsPublished &&
                !sl.Services.Entity.IsMaxOrdersExceeded &&
                !sl.Services.Entity.IsHidden &&
                sl.Services.Entity.IsRenderingEnabled &&
                sl.Services.Entity.IsApproved &&
                sl.IsEnabled &&
                sl.Locations.IsEnabled);

        // Apply saved services filter if needed
        if (filtersForReadDto.IsSavedService && entityId != null && entityId != Guid.Empty)
        {
            var savedServiceIds = _entitySavedServicesUnitOfWork.ReadUntrackedEntities()
                .Where(ess => ess.EntityId == entityId)
                .Select(ess => ess.ServiceId)
                .ToList();
            
            query = query.Where(sl => savedServiceIds.Contains(sl.ServiceId));
        }

        // Apply my services filter
        if (filtersForReadDto.MyServicesOnly)
        {
            query = query.Where(sl => sl.Services.EntityId == userEntityId);
        }

        // Apply internal only filter
        query = query.Where(sl =>
            sl.Services.EntityId == userEntityId || !sl.Services.InternalOnly);

        // Apply state filter
        if (!string.IsNullOrEmpty(filtersForReadDto.SearchState))
        {
            query = query.Where(sl =>
                sl.Locations.Address.State == filtersForReadDto.SearchState);
        }

        // Apply categories filter
        if (filtersForReadDto.CategoriesKeys != null && filtersForReadDto.CategoriesKeys.Any())
        {
            query = query.Where(sl =>
                sl.Services.serviceCategories.Any(sc =>
                    filtersForReadDto.CategoriesKeys.Contains(sc.Categories.Key)));
        }

        return query;
    }

    private IQueryable<ServicesForReadDto> ApplySieveFilter(SieveModel sieveModel, IQueryable<ServicesForReadDto> queryableServices)
    {
        if (string.IsNullOrEmpty(sieveModel.Filters))
        {
            return _sieveProcessor.Apply(sieveModel, queryableServices);
        }

        // Pre-process search terms more efficiently
        var searchTerms = sieveModel.Filters.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (searchTerms.Length == 0)
        {
            return _sieveProcessor.Apply(sieveModel, queryableServices);
        }

        // Separate filters more efficiently
        var (numericFilters, textFilters) = CategorizeSearchTerms(searchTerms);

        // Apply numeric filters first if they exist
        if (numericFilters.Count > 0)
        {
            queryableServices = ApplyNumericFilters(queryableServices, numericFilters);
        }

        // Apply text filters if they exist
        if (textFilters.Count > 0)
        {
            sieveModel.Filters = BuildTextFilterExpression(textFilters);
        }
        else
        {
            sieveModel.Filters = null;
        }

        return _sieveProcessor.Apply(sieveModel, queryableServices);
    }

    // Helper method to categorize search terms
    private static (HashSet<string> NumericFilters, List<string> TextFilters) CategorizeSearchTerms(string[] searchTerms)
    {
        var numericFilters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var textFilters = new List<string>();

        foreach (var term in searchTerms)
        {
            if (IsNumericFilter(term))
                numericFilters.Add(term);
            else
                textFilters.Add(term);
        }

        return (numericFilters, textFilters);
    }

    // Helper method to identify numeric filters
    private static bool IsNumericFilter(string term)
    {
        return ((term.Any(char.IsDigit) && term.Any(char.IsLetter)) || int.TryParse(term, out _));
    }

    // Helper method to apply numeric filters
    private IQueryable<ServicesForReadDto> ApplyNumericFilters(
        IQueryable<ServicesForReadDto> query,
        HashSet<string> numericFilters)
    {
        // More efficient in-memory filtering for complex relationships
        return query
            .AsEnumerable()
            .Where(sl => sl.Services?.ServiceBillableItems?
                .Any(sbi => numericFilters.Contains(sbi.BillableItems?.Hcpcs)) ?? false)
            .AsQueryable();
    }

    // Helper method to build text filter expression
    private static string BuildTextFilterExpression(List<string> textFilters)
    {
        const string textSearchFields = "Services.Name|Services.Entity.Name|Services.Entity.DoingBusinessAsName";
        return string.Join(",", textFilters.Select(t => $"({textSearchFields})@=*{t}"));
    }

    private async Task<List<ServicesForReadDto>> GetEntityImage(List<ServicesForReadDto> services)
    {
        if (services.Count == 0 || !services.Any(s => s.EntityImageId.HasValue))
        {
            return services;
        }

        var imageIds = services
        .Where(s => s.EntityImageId.HasValue)
        .Select(s => s.EntityImageId.Value)
        .Distinct()
        .ToList();

        var imageDictionary = new Dictionary<Guid, string>();

        foreach (var id in imageIds)
        {
            var result = await _fileService.GetFileAsync(id);
            if (result.IsT0)
            {
                imageDictionary[id] = result.AsT0;
            }
        }

        // Now assign from cached dictionary
        foreach (var service in services)
        {
            if (service.EntityImageId.HasValue && imageDictionary.TryGetValue(service.EntityImageId.Value, out var image))
            {
                service.EntityImage = image;
            }
        }

        imageDictionary.Clear();

        return services;
    }


}