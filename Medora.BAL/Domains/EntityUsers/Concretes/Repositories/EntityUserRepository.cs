public class EntityUserRepository : BaseRepository<EntityUsers>, IEntityUserRepository
{
    private readonly ISieveProcessor _sieveProcessor;
    private readonly IFileService _fileService;
    private readonly IUserService _userService;
    private readonly IIdentificationRepository _identificationRepository;
    private readonly INPIsRepository _npisRepository;
    private readonly IGenericService _genericService;
    private readonly IEntityUserPreferencesRepository _entityUserPreferencesRepository;

    public EntityUserRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor, IFileService fileService, IUserService userService, IIdentificationRepository identificationRepository, INPIsRepository npisRepository, IGenericService genericService, IEntityUserPreferencesRepository entityUserPreferencesRepository) : base(dbContext)
    {
        _sieveProcessor = sieveProcessor;
        _fileService = fileService;
        _userService = userService;
        _identificationRepository = identificationRepository;
        _npisRepository = npisRepository;
        _genericService = genericService;
        _entityUserPreferencesRepository = entityUserPreferencesRepository;
    }

    public async Task<List<Guid>> GetEntityIdsExistsForUser(string userId)
    {
        var entitiesId = await _table.AsNoTracking()
            .Where(j => j.ApplicationUserId == userId)
            .Select(j => j.EntityId)
            .ToListAsync();
        return entitiesId;
    }

    public async Task<List<EntityUserForReadDto>> GetEntityUsers(Guid entityId, SieveModel sieveModel)
    {
        var entityUsers = _table.AsNoTracking()
            .Where(eu => eu.EntityId == entityId)
            .Select(eu => new EntityUserForReadDto
            {
                ApplicationUserId = eu.ApplicationUserId,
                EntityId = eu.EntityId,
                Id = eu.Id,
                IsEnabled = eu.IsEnabled,
                IsCertified = eu.IsCertified,
                LastCertifiedDate = eu.LastCertifiedDate != null ? DateTime.SpecifyKind(eu.LastCertifiedDate.Value, DateTimeKind.Utc) : null,
                IsApproved = eu.IsApproved,
                IsDeleted = eu.IsDeleted,
                IsOwner = eu.IsOwner,
                IsInvitedAsAProvider = eu.IsProvider
            });
        entityUsers = _sieveProcessor.Apply(sieveModel, entityUsers);
        return await entityUsers.ToListAsync();
    }

    public async Task<List<string>> GetEntityUsersIds(Guid entityId)
    => await _table
        .AsNoTracking()
        .Where(eu => eu.EntityId == entityId && eu.IsEnabled == true && eu.IsCertified == true)
        .Select(eu => eu.ApplicationUserId)
        .ToListAsync();

    // Retrieves the list of certified, enabled providers for the given entity
    // and enriches them with user info, profile image, and NPI number
    public async Task<List<EntityUsersProvidersForReadDto>> GetEntityUsersProviders(Guid entityId)
    {
        // Step 1: Determine allowed providers for the current user
        var (allowedProviderIds, _) = await _genericService.GetEntityUserTeamsProvidersIds();

        IQueryable<EntityUsers> query = _table.AsNoTracking()
            .Where(eu => eu.EntityId == entityId && eu.IsProvider && eu.IsEnabled && eu.IsCertified);

        // Restrict to allowed IDs if required
        if (allowedProviderIds != null)
        {
            query = query.Where(eu => allowedProviderIds.Contains(eu.ApplicationUserId));
        }

        // Step 2: Load the base provider info (entity user ID and application user ID)
        var providers = await query
            .Select(eu => new EntityUsersProvidersForReadDto
            {
                Id = eu.ApplicationUserId,
                EntityUserId = eu.Id
            }).ToListAsync();

        // No providers? Short-circuit
        if (!providers.Any())
            return providers;

        // Step 3: Collect user IDs
        var userIds = providers.Select(p => p.Id).ToList();

        // Step 4: Load all enrichment data in parallel
        var users = await _userService.GetUsersByIds(userIds);
        var npis = await _npisRepository.GetProvidersNpiByUserIdsAsync(userIds);

        // Create a dictionary for fast lookup
        var userDict = users.ToDictionary(u => u.Id);

        // Step 5: Enrich provider records
        foreach (var provider in providers)
        {
            if (userDict.TryGetValue(Guid.Parse(provider.Id), out var user))
            {
                provider.FirstName = user.FirstName;
                provider.MiddleName = user.MiddleName;
                provider.LastName = user.LastName;
                provider.DateOfBirth = user.DateOfBirth;
                provider.UserImage = user.UserImage;

                provider.FullName = new NamingFormatter
                {
                    FirstName = provider.FirstName,
                    LastName = provider.LastName,
                    NamingFormatterType = "FL"
                }.ToString();
            }
           
            // Set NPI if available
            if (npis.TryGetValue(provider.Id, out var npi))
                provider.Npi = npi;
        }

        return providers;
    }

    public async Task<List<PracticeUsersToImpersonateForReadDto>> GetPracticeUsersToImpersonate(Guid practiceId)
    {
        var result =
             await _table
             .AsNoTracking()
             .Where(eu => eu.EntityId == practiceId && eu.IsCertified && eu.IsEnabled)
             .Select(eu => new PracticeUsersToImpersonateForReadDto
             {
                 FullName = new NamingFormatter() { FirstName = eu.ApplicationUser.FirstName, LastName = eu.ApplicationUser.LastName, NamingFormatterType = "FL" }.ToString(),
                 UserId = eu.ApplicationUserId
             })
             .ToListAsync();
        return result;
    }

    public async Task<List<EntityUserEnterForReadDto>> GetUserEntitiesById(string userId)
    {
        var userEntitiesList = await _table
            .AsNoTracking()
            .Where(q => q.ApplicationUserId == userId && q.IsEnabled && q.IsCertified && q.Entity.IsEnabled)
            .AsSplitQuery()
            .Select(q => new
            {
                q.Id,
                q.EntityId,
                EntityName = q.Entity.Name,
                q.Entity.EntityType,
                q.Entity.EntityImage,
                q.Entity.IsRenderingEnabled,
                q.Preferences,
                q.ApplicationUserId,
                IdentificationId = q.Entity.Identifications.Id
            })
            .ToListAsync();

        // Preload roles in parallel to avoid N calls
        var rolesMap = new Dictionary<Guid, Roles?>();
        foreach (var item in userEntitiesList)
        {
            if (!rolesMap.ContainsKey(item.EntityId))
            {
                var role = await _userService.GetEntityUserRole(item.EntityId, item.ApplicationUserId);
                rolesMap[item.EntityId] = role;
            }
        }

        var result = new List<EntityUserEnterForReadDto>();

        foreach (var userEntity in userEntitiesList)
        {
            var role = rolesMap[userEntity.EntityId];

            string entityImageUrlForDto = null;
            if (userEntity.EntityImage is not null)
            {
                var entityImageUrl = await _fileService.GetFileAsync((Guid)userEntity.EntityImage);
                if (entityImageUrl.IsT0)
                    entityImageUrlForDto = entityImageUrl.AsT0;
            }

            var lastDashboardViewPref = userEntity.Preferences
                .FirstOrDefault(p => p.Key == nameof(UserPreferencesForReadDto.LastDashboardView));
            var isDefaultPracticePref = userEntity.Preferences
                .FirstOrDefault(p => p.Key == nameof(UserPreferencesForReadDto.IsDefaultPractice));

            var lastDashboardView = DashboardView.Rendering;
            if (lastDashboardViewPref is not null && Enum.TryParse<DashboardView>(lastDashboardViewPref.Value, out var parsedView))
            {
                lastDashboardView = parsedView;
            }

            UserPreferenceForCreateOrUpdateDto newPref = null;

            if (isDefaultPracticePref is null)
            {
                newPref = await _entityUserPreferencesRepository.ChangeUserPreferences(new UserPreferenceForCreateOrUpdateDto
                {
                    EntityUserId = userEntity.Id,
                    Key = nameof(UserPreferencesForReadDto.IsDefaultPractice),
                    Value = Convert.ToInt32(false).ToString()
                });
            }

            bool isDefaultPractice = (newPref?.Value ?? isDefaultPracticePref?.Value) == Convert.ToInt32(true).ToString();


            result.Add(new EntityUserEnterForReadDto
            {
                EntityId = userEntity.EntityId,
                EntityName = userEntity.EntityName,
                EntityType = userEntity.EntityType,
                EntityImage = userEntity.EntityImage,
                IsRenderingEnabled = userEntity.IsRenderingEnabled,
                LastDashboardView = role == Roles.OrderingOnlyStaff ? DashboardView.Ordering : lastDashboardView,
                IsDefaultPractice = isDefaultPractice,
                IdentificationId = userEntity.IdentificationId,
                EntityImageUrl = entityImageUrlForDto,
                EntityUserRole = role
            });
        }

        rolesMap.Clear();

        return result;
    }


    public async Task<EntityUsers> IsUniqueIndexExist(Guid entityId, string userId)
    {
        var record = await _table.FirstOrDefaultAsync(e => e.EntityId == entityId && e.ApplicationUserId == userId);
        if (record is null)
            return null;
        return record;
    }

    public async Task<int> NumberOfEntityStaff(Guid entityId)
     => await _table
      .Where(eu => eu.EntityId == entityId && eu.IsEnabled == true && eu.IsCertified == true)
      .CountAsync();

    public async Task<List<EntityUsers>> GetEntityUsersWithApplicationUsersAsync(Expression<Func<EntityUsers, bool>> expression)
    {
        return await _table
            .AsSplitQuery()
            .Include(eu => eu.ApplicationUser)  // Ensure ApplicationUser is loaded
            .Where(expression)
            .ToListAsync();
    }

}