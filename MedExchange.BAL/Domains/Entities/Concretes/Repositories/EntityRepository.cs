public class EntityRepository : BaseRepository<Entity>, IEntityRepository
{
    private readonly IJoiningRequestsRepository _joiningRequestsRepository;
    private readonly IServicesRepository _servicesRepository;
    private readonly IAddressesRepository _addressesRepository;
    private readonly IFileService _fileService;
    private readonly ISieveProcessor _sieveProcessor;
    private readonly DbSet<Addresses> _addressesTable;

    public EntityRepository(ApplicationDbContext dbContext, IJoiningRequestsRepository joiningRequestsRepository, IServicesRepository servicesRepository, IAddressesRepository addressesRepository, IFileService fileService, ISieveProcessor sieveProcessor) : base(dbContext)
    {
        _joiningRequestsRepository = joiningRequestsRepository;
        _servicesRepository = servicesRepository;
        _addressesRepository = addressesRepository;
        _fileService = fileService;
        _sieveProcessor = sieveProcessor;
        _addressesTable = dbContext.Set<Addresses>();
    }

    public async Task<List<EntitiesToBeJoinedCreateDto>> GetAllEntitiesToBeJoinedAsyncWithSpecificFields(string userId)
    {
        var entityIdsHasJoinedRequests = await _joiningRequestsRepository.GetJoinedRequestEntityIdsForUser(userId);
        var selectedEntities = new List<EntitiesToBeJoinedCreateDto>();

        selectedEntities = await _table
           .AsNoTracking()
           .Where(e => 
                e.IsEnabled == true && 
                e.IsHidden == false &&
                e.DeletedAt == null &&
                e.EntityType == EntityType.Group && 
                !entityIdsHasJoinedRequests.Contains(e.Id)
           )
           .Select(a => new EntitiesToBeJoinedCreateDto
           {
               BaseId = a.Id,
               Name = a.Name,
               EntityImage = a.EntityImage,
               EntityPrincipalAddressId = a.EntityPrincipalAddressId,
               IdentificationId = a.Identifications.Id,
               Description = a.Description,
           }).ToListAsync();

        return selectedEntities;
    }

    public async Task<EntityFavouritePracticesForReadDto> GetFavoritePracticesData(Guid favouritePracticeId)
    {
        var practiceData = await _table
            .AsNoTracking()
            .Where(e => 
                e.Id == favouritePracticeId && 
                e.IsHidden == false && 
                e.IsEnabled == true && 
                e.DeletedAt == null &&
                e.IsApproved
            )
            .Select(fp => new EntityFavouritePracticesForReadDto
            {
                PracticeId = fp.Id,
                Name = fp.Name,
                MemberSince = DateTime.SpecifyKind(fp.CreatedAt, DateTimeKind.Utc),
                Description = fp.Description,
                EntityPrincipalAddressId = fp.EntityPrincipalAddressId,
                FavouritePracticeImageId = fp.EntityImage,
            })
            .FirstOrDefaultAsync();
        if (practiceData is not null)
        {
            practiceData.NumberOfServices = await _servicesRepository.NumberOfEntityServices(practiceData.PracticeId);
            practiceData.PracticePrincipalAddress = await _addressesRepository.GetAddressDetailsByAddressId(practiceData.EntityPrincipalAddressId);
            if (practiceData?.FavouritePracticeImageId is not null)
            {
                var favouritePracticeResult = await _fileService.GetFileAsync((Guid)practiceData.FavouritePracticeImageId);
                if (favouritePracticeResult.IsT0)
                    practiceData.PracticeImage = favouritePracticeResult.AsT0;
            }
        }
        return practiceData;
    }

    public async Task<DateTime> GetCreatedAt(Guid entityId)
    => await _table
        .AsNoTracking()
        .Where(e => e.Id == entityId)
        .Select(e => e.CreatedAt)
        .FirstOrDefaultAsync();

    public async Task<string> GetDBAName(Guid entityId)
    => await _table.AsNoTracking().Where(e => e.Id == entityId)
        .Select(e => e.DoingBusinessAsName)
        .FirstOrDefaultAsync();

    public async Task<string> GetEntityName(Guid entityId)
    => await _table
        .AsNoTracking()
        .Where(e => e.Id == entityId)
        .Select(e => e.Name)
        .FirstOrDefaultAsync();

    public async Task<PracticeProfileForReadDto> GetPracticeProfileById(Guid practiceId, Guid currentEntityId)
    {
        var userEntityGuid = currentEntityId;

        var profile = await _table
            .AsNoTracking()
            .Where(e => e.Id == practiceId)
            .Select(e => new PracticeProfileForReadDto
            {
                PracticeName = e.Name,
                MemberSince = e.CreatedAt,
                NumbersOfServices = e.Services
                    .Count(s =>
                        s.IsPublished &&
                        s.ServiceLocations.Any(sl => sl.IsEnabled && sl.Locations.IsEnabled) &&
                        (s.EntityId == userEntityGuid || !s.InternalOnly)
                    ),
                PracticeServices = e.Services
                    .Where(s =>
                        s.IsPublished &&
                        s.ServiceLocations.Any(sl => sl.IsEnabled && sl.Locations.IsEnabled) &&
                        (s.EntityId == userEntityGuid || !s.InternalOnly)
                    )
                    .Select(s => new EntityServicesForReadDto
                    {
                        Id = s.Id,
                        EntityId = s.EntityId,
                        Name = s.Name,
                        Description = s.Description,
                        MinFees = s.MinFees,
                        ServiceType = s.ServiceType,
                        IsSavedService = s.SavedServices.Any(ss => ss.EntityId == currentEntityId)
                    })
                    .ToList(),
                IsFavouritePractice = e.FavouritePractices.Any(fp => fp.FavouritePracticeId == practiceId)
            }).FirstOrDefaultAsync();

        return profile;
    }


    public async Task<TechnicalSupportReadDto> ReadTechnicalSupportInfoByEntityId(Guid id)
    {
        var selectedStrings = await _table.AsNoTracking().Where(s => s.Id == id).Select(a => new TechnicalSupportReadDto
        {
            TechnicalSupportEmail = a.TechnicalSupportEmail,
            TechnicalSupportName = a.TechnicalSupportName,
            TechnicalSupportPhoneNumber = a.TechnicalSupportPhoneNumber
        }).FirstOrDefaultAsync();
        return selectedStrings;
    }

    public async Task<string> GetEntityImage(Guid entityId)
    {
        var entityImageId = await _table.AsNoTracking()
            .Where(e => e.Id == entityId)
            .Select(e => e.EntityImage)
            .FirstOrDefaultAsync();
        if (entityImageId is not null)
        {
            var entityImageResult = await _fileService.GetFileAsync((Guid)entityImageId);
            if (entityImageResult.IsT0)
                return entityImageResult.AsT0;
        }
        return string.Empty;
    }

    public async Task<List<PracticesForReadDto>> GetAllPracticesExceptLoggedInPractice(Guid entityId, SieveModel sieveModel)
    {
        var query =
            from e in _table.AsNoTracking()
            where e.Id != entityId
                  && e.Id != Guid.Empty
                  && !e.IsHidden
                  && e.IsApproved
                  && e.IsEnabled
                  && e.DeletedAt == null
                  && e.Services.Any(s =>
                    s.IsPublished && !s.InternalOnly &&
                    s.ServiceLocations.Any(sl => sl.IsEnabled && sl.Locations.IsEnabled)
                )
            join a in _addressesTable.AsNoTracking() on e.EntityPrincipalAddressId equals a.Id into addrJoin
            from a in addrJoin.DefaultIfEmpty() // LEFT OUTER JOIN (addresses might be null)
            select new PracticesForReadDto
            {
                PracticeId = e.Id,
                EntityPrincipalAddressId = e.EntityPrincipalAddressId,
                MemberSince = DateTime.SpecifyKind(e.CreatedAt, DateTimeKind.Utc),
                Name = e.Name,
                Description = e.Description,
                PracticeImageId = (Guid)e.EntityImage,
                NumberOfServices = e.Services
                    .Count(s =>
                        s.IsPublished && !s.InternalOnly &&
                        s.ServiceLocations.Any(sl => sl.IsEnabled && sl.Locations.IsEnabled) 
                    ),
                PracticePrincipalAddress = a == null ? null : new AddressesForReadDto
                {
                    City = a.City,
                    State = a.State,
                    LineOne = a.LineOne,
                    LineTwo = a.LineTwo,
                    ZipCode = a.ZipCode,
                },
                IsFavouritePractice = e.FavouritePractices.Any(fp => fp.EntityId == entityId)
            };

        // Apply sieve filtering to the result
        var filteredQuery = _sieveProcessor.Apply(sieveModel, query);

        var practices = await filteredQuery.ToListAsync();

        return practices;
    }

    public async Task<int> GetPracticesCountByEntityIdAndFilter(Guid entityId, SieveModel sieveModel)
    {
        var queryableRecords = _table
            .AsNoTracking()
            .Where(e =>
                e.Id != entityId &&
                e.Id != Guid.Empty &&
                !e.IsHidden &&
                e.IsApproved &&
                e.IsEnabled &&
                e.DeletedAt == null &&
                e.Services.Any(s =>
                    s.IsPublished && !s.InternalOnly &&
                    s.ServiceLocations.Any(sl => sl.IsEnabled && sl.Locations.IsEnabled)
                )
            );

        queryableRecords = _sieveProcessor.Apply(sieveModel, queryableRecords);
        var count = await queryableRecords.CountAsync();
        return count;
    }

    public async Task<List<Guid>> GetAllEntityIds()
        => await _table
            .AsNoTracking()
            .Where(e => e.Id != Guid.Empty && e.IsHidden == false && e.DeletedAt == null)
            .Select(e => e.Id)
            .ToListAsync();

    public async Task<List<AllPracticesForAdminReadDto>> GetAllPracticesForAdmin(SieveModel sieveModel)
    {
        var records = _table.AsNoTracking()
            .Where(e => e.Id != Guid.Empty && e.Identifications.DueDiligenceVerificationQueues != null && e.DeletedAt == null)
            .Select(e => new AllPracticesForAdminReadDto
            {
                Id = e.Id,
                Name = e.Name,
                OwnerName = e.EntityUsers.Where(eu => eu.IsOwner == true).Select(eu => eu.ApplicationUser.Id).FirstOrDefault(),
                Fees = e.Fees,
                ServiceChargeCapacity = e.ServiceChargeCapacity,
                InternalPracticeFees = e.InternalPracticeFees,
                SupplyFees = e.SupplyFees,
                IsEnabled = e.IsEnabled,
                IsHidden = e.IsHidden,
                Status = e.Identifications.DueDiligenceVerificationQueues.Status,
                DueDiligenceId = e.Identifications.DueDiligenceVerificationQueues.Id
            });
        records = _sieveProcessor.Apply(sieveModel, records);
        return await records.ToListAsync();
    }

    public async Task<int> GetAllPracticesForAdminCountByFilterAndSort(SieveModel sieveModel)
    {
        var queryableRecords =
             _table
             .AsNoTracking()
             .Where(e => e.Id != Guid.Empty && e.Identifications.DueDiligenceVerificationQueues != null && e.DeletedAt == null);
        queryableRecords = _sieveProcessor.Apply(sieveModel, queryableRecords);
        var count = await queryableRecords.CountAsync();
        return count;
    }

    public async Task<List<Practices>> GetAllPracticesName()
    => await _table.Where(e => e.Id != Guid.Empty && e.DeletedAt == null)
        .Select(e => new Practices
        {
            Id = e.Id,
            Name = e.Name,
        })
        .ToListAsync();

    public async Task<List<Practices>> GetAllPracticesNameExceptEntityId(Guid entityId)
    => await _table.Where(e => e.Id != Guid.Empty && e.Id != entityId && e.DeletedAt  == null)
        .Select(e => new Practices
        {
            Id = e.Id,
            Name = e.Name,
        })
        .ToListAsync();
}