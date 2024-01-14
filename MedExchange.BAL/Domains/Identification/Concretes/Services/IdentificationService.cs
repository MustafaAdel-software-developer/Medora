namespace MedExchange.BAL.Domains.Identification.Concretes.Services
{
    public class IdentificationService : IIdentificationService
    {
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly IBaseUnitOfWork<TeamsEntityUsers> _teamsEntityUsersUnitOfWork;
        private readonly ITeamsUnitOfWork _teamsUnitOfWork;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWork;
        private readonly IIdentificationUnitOfWork _identificationUnitOfWork;
        private readonly IDueDiligenceUnitOfWork _dueDiligenceUnitOfWork;
        private readonly INPIsUnitOfWork _NPIsUnitOfWork;
        private readonly IMedicalLicenseUnitOfWork _medicalLicenseUnitOfWork;
        private readonly IAssignTaxonomiesUnitOfWork _assignTaxonomiesUnitOfWork;
        private readonly IStatesUnitOfWork _statesUnitOfWork;
        private readonly ITaxonomiesUnitOfWork _taxonomiesUnitOfWork;
        private readonly IAddressesUnitOfWork _addressesUnitOfWork;
        private readonly ILocationsUnitOfWork _locationUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly IEntityService _entityService;
        private readonly IFileService _fileService;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserService _userService;
        private readonly IEncryptionService _encryptionService;
        private readonly IUserJourneyUnitOfWork _userJourneyUnitOfWork;
        private readonly IEntityUserService _entityUserService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICurrentUser _currentUser;
        private readonly IInvitationService _invitationService;
        private readonly IBaseUnitOfWork<Links> _linksUnitOfWork;
        private readonly IUrlHelper _urlHelper;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IDataProtector _dataProtector;
        private readonly IHubContext<NotificationHub, INotificationHubClient> _notify;
        private readonly ITwilioSmsService _twilioSmsService;
        private readonly IEntityUserNotificationsService _entityUserNotificationsService;
        private readonly IUserNotificationsService _userNotificationsService;
        private readonly IUserNotificationsUnitOfWork _userNotificationsUnitOfWork;
        private readonly IEntitySettingsUnitOfWork _entitySettingsUnitOfWork;
        private readonly INotificationAuditLogUnitOfWork _notificationAuditLogUnitOfWork;
        private readonly IEntityUserPreferencesUnitOfWork _entityUserPreferencesUnitOfWork;

        public IdentificationService(IEntityUnitOfWork entityUnitOfWork, IEntityUserUnitOfWorks entityUserUnitOfWork,
            IIdentificationUnitOfWork identificationUnitOfWork, INPIsUnitOfWork NPIsUnitOfWork,
            IBaseUnitOfWork<TeamsEntityUsers> teamsEntityUsersUnitOfWork,
            IMedicalLicenseUnitOfWork medicalLicenseUnitOfWork, IAssignTaxonomiesUnitOfWork assignTaxonomiesUnitOfWork,
            IStatesUnitOfWork statesUnitOfWork, ITeamsUnitOfWork teamsUnitOfWork,
            ITaxonomiesUnitOfWork taxonomiesUnitOfWork, IDueDiligenceUnitOfWork dueDiligenceUnitOfWork,
            IAddressesUnitOfWork addressesUnitOfWork, ILocationsUnitOfWork locationUnitOfWork,
            IFileService fileService, IGenericService genericService, IEntityService entityService, RoleManager<ApplicationRole> roleManager,
            ApplicationDbContext dbContext, IUserJourneyUnitOfWork userJourneyUnitOfWork, IUserService userService, IEncryptionService encryptionService,
            IEntityUserService entityUserService, UserManager<ApplicationUser> userManager, IEmailService emailService, IWebHostEnvironment webHostEnvironment,
            ICurrentUser currentUser, IInvitationService invitationService, IBaseUnitOfWork<Links> linksUnitOfWork, IUrlHelper urlHelper,
            IHttpContextAccessor contextAccessor, IDataProtectionProvider dataProtectionProvider, IHubContext<NotificationHub, INotificationHubClient> notify,
            ITwilioSmsService twilioSmsService, IEntityUserNotificationsService entityUserNotificationsService,
            IUserNotificationsService userNotificationsService, IUserNotificationsUnitOfWork userNotificationsUnitOfWork,
            IEntitySettingsUnitOfWork entitySettingsUnitOfWork, INotificationAuditLogUnitOfWork notificationAuditLogUnitOfWork,
            IEntityUserPreferencesUnitOfWork entityUserPreferencesUnitOfWork)
        {
            _entityUnitOfWork = entityUnitOfWork;
            _entityUserUnitOfWork = entityUserUnitOfWork;
            _teamsEntityUsersUnitOfWork = teamsEntityUsersUnitOfWork;
            _teamsUnitOfWork = teamsUnitOfWork;
            _identificationUnitOfWork = identificationUnitOfWork;
            _NPIsUnitOfWork = NPIsUnitOfWork;
            _medicalLicenseUnitOfWork = medicalLicenseUnitOfWork;
            _assignTaxonomiesUnitOfWork = assignTaxonomiesUnitOfWork;
            _statesUnitOfWork = statesUnitOfWork;
            _taxonomiesUnitOfWork = taxonomiesUnitOfWork;
            _dueDiligenceUnitOfWork = dueDiligenceUnitOfWork;
            _addressesUnitOfWork = addressesUnitOfWork;
            _genericService = genericService;
            _entityService = entityService;
            _locationUnitOfWork = locationUnitOfWork;
            _fileService = fileService;
            _roleManager = roleManager;
            _dbContext = dbContext;
            _userJourneyUnitOfWork = userJourneyUnitOfWork;
            _userService = userService;
            _encryptionService = encryptionService;
            _entityUserService = entityUserService;
            _userManager = userManager;
            _emailService = emailService;
            _webHostEnvironment = webHostEnvironment;
            _currentUser = currentUser;
            _invitationService = invitationService;
            _linksUnitOfWork = linksUnitOfWork;
            _urlHelper = urlHelper;
            _contextAccessor = contextAccessor;
            _dataProtector = dataProtectionProvider.CreateProtector("MedExchange.BAL.IdentificationService");
            _notify = notify;
            _twilioSmsService = twilioSmsService;
            _entityUserNotificationsService = entityUserNotificationsService;
            _userNotificationsService = userNotificationsService;
            _userNotificationsUnitOfWork = userNotificationsUnitOfWork;
            _entitySettingsUnitOfWork = entitySettingsUnitOfWork;
            _notificationAuditLogUnitOfWork = notificationAuditLogUnitOfWork;
            _entityUserPreferencesUnitOfWork = entityUserPreferencesUnitOfWork;
        }

        public async Task<OneOf<IdentificationFlowForReadDto, Response>> CreateEntityIdentificationFlow(IdentificationFlowForCreateDto dto)
        {
            // ---------------------------------------------
            // Step 1: Validate user existence
            var responses = await _genericService.CheckUserExistsById(dto.ApplicationUserId);
            if (responses is not null)
                return responses;

            // ---------------------------------------------
            // Step 2: Handle Individual entity type-specific checks
            if (dto.Entity.EntityType == EntityType.Individual)
            {
                // Validate if the Tax ID already exists
                var existingRecordsForTaxId = await CheckExistingRecordsForTaxId(dto.Identification.TaxID, Guid.Empty);
                if (existingRecordsForTaxId is not null)
                    return existingRecordsForTaxId;

                // Check if the user already owns an individual practice
                var userOwnIndividualCheck = await _identificationUnitOfWork
                    .ReadRecordByExpressionAsync(i => i.ModelId == dto.ApplicationUserId && i.ModelType == EntityType.Individual);

                if (userOwnIndividualCheck is not null)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserOwnsAnIndividualPractice);
            }

            // ---------------------------------------------
            // Step 3: Create the Entity record
            var createdEntityResult = await CreateEntityAsync(dto);
            if (createdEntityResult.IsT1)
                return createdEntityResult.AsT1;

            var createdEntity = createdEntityResult.AsT0;

            // ---------------------------------------------
            // Step 4: Create default General Settings for the new Entity
            var generalSettingsDto = new GeneralSettingsForCreateOrUpdateDto()
            {
                DefaultTimeZone = dto.Entity.DefaultTimeZone,
                IsIncludeOrderBarcodeOnCheckInPass = true
            };
            await _entitySettingsUnitOfWork.ChangeEntitySettings(generalSettingsDto, createdEntity.Id);

            // ---------------------------------------------
            // Step 5: Generate self-signed certificate for entity encryption
            var entityCertificate = _encryptionService.GenerateSelfSignedCertificate(createdEntity.Id.ToString());

            // ---------------------------------------------
            // Step 6: Create location record for the entity
            await CreateLocationAsync(createdEntity);

            // ---------------------------------------------
            // Step 7: Map principal address to read DTO
            var entityPrincipalAddress = await _addressesUnitOfWork.ReadByIdAsync(createdEntity.EntityPrincipalAddressId);
            var entityReadDto = createdEntity.Adapt<EntityForReadDto>();
            entityReadDto.EntityPrincipalAddress = entityPrincipalAddress.Adapt<AddressesForReadDto>();

            // ---------------------------------------------
            // Step 8: Create Entity User
            var entityUserReadDto = await CreateEntityUserAsync(dto, createdEntity);
            var tokenUserId = _currentUser.GetUserId();

            // ---------------------------------------------
            // Step 9: Create notifications for Individual providers
            if (dto.Entity.EntityType == EntityType.Individual)
            {
                await _entityUserNotificationsService.CreateProviderNotificationsInPractice(entityUserReadDto.Id);
                await _userNotificationsService.CreateProviderNotifications(tokenUserId);
            }

            // ---------------------------------------------
            // Step 10: Create general user notifications (for all entity types)
            await _entityUserNotificationsService.CreateUserNotificationsInPractice(entityUserReadDto.Id);
            await _entityUserNotificationsService.CreateOwnerNotifications(entityUserReadDto.Id);

            // ---------------------------------------------
            // Step 11: Create Identification record
            var identificationCreatedResult = await CreateIdentificationAsync(dto, createdEntity);
            if (identificationCreatedResult.IsT1)
                return identificationCreatedResult.AsT1;

            var identificationCreated = identificationCreatedResult.AsT0;
            var identificationReadDto = identificationCreated.Adapt<IdentificationForReadDto>();

            // ---------------------------------------------
            // Step 12: TEMPORARY ROLE ASSIGNMENT (to be moved after approval queue)
            var roleName = Enum.GetName(typeof(Roles), 3);
            var role = _roleManager.FindByNameAsync(roleName).Result;
            var userRole = new ApplicationUserRole
            {
                UserId = dto.ApplicationUserId,
                EntityId = createdEntity.Id,
                RoleId = role.Id,
                CreatedAt = DateTime.UtcNow,
                IsEnabled = true
            };

            _dbContext.Add(userRole);
            await _dbContext.SaveChangesAsync();

            // ---------------------------------------------
            // Step 13: Log user journey step
            var userJourneyRecord = new UserJourney
            {
                ActionStatus = SetupStatus.CreatedEntityWithIdentification,
                UserId = dto.ApplicationUserId,
                EntityId = createdEntity.Id
            };
            await _userJourneyUnitOfWork.CreateAsync(userJourneyRecord);

            // ---------------------------------------------
            // Step 14: Mark existing identity capture sessions as expired
            await MarkCaptureIdentitySessionsAsExpiredAsync(dto.ApplicationUserId, null);

            // ---------------------------------------------
            // Step 15: Create EntityUserPreferences for the user
            var entityUserId = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(
                eu => eu.ApplicationUserId == dto.ApplicationUserId && eu.EntityId == createdEntity.Id,
                eu => eu.Id
            );

            var entityUserPrefs = new List<Common.Entities.EntityUserPreferences>
            {
                new Common.Entities.EntityUserPreferences
                {
                    EntityUserId = entityUserId,
                    Key = nameof(UserPreferencesForReadDto.IsDefaultPractice),
                    Value = Convert.ToInt32(false).ToString()
                }
            };

            await _entityUserPreferencesUnitOfWork.AddRangeAsync(entityUserPrefs);
            await _dbContext.SaveChangesAsync();

            // ---------------------------------------------
            // Step 16: Build and return the complete IdentificationFlow response DTO
            return new IdentificationFlowForReadDto
            {
                EntityUser = entityUserReadDto,
                Entity = entityReadDto,
                Identification = identificationReadDto
            };
        }


        public async Task<OneOf<IncompleteIdentificationForReadDto, Response>> GetSelfieAndIdentityDataForIndividual(Guid identificationId)
        {
            var identificationResult = await _genericService.GetRecordExist(_identificationUnitOfWork, i => i.Id == identificationId && i.ModelType == EntityType.Individual);
            if (identificationResult.IsT1) return identificationResult.AsT1;
            var userIdFromToken = _currentUser.GetUserId();

            var identification = identificationResult.AsT0;
            if (userIdFromToken != identification.ApplicationUserId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            var dataReadDto = new IncompleteIdentificationForReadDto();
            if (identification?.IdentityImageId is not null)
            {
                var identityId = _dataProtector.Unprotect(identification.IdentityImageId);
                var identityImgResult = await _fileService.GetFileBase64Async(Guid.Parse(identityId));
                if (identityImgResult.IsT0)
                    dataReadDto.IdentityImage = identityImgResult.AsT0;
                dataReadDto.IdentityImageType = await _fileService.GetFilePropertyNameById(Guid.Parse(identityId));
            }
            if (identification?.SelfieImageId is not null)
            {
                var selfieId = _dataProtector.Unprotect(identification.SelfieImageId);
                var selfieResult = await _fileService.GetFileBase64Async(Guid.Parse(selfieId));
                if (selfieResult.IsT0)
                    dataReadDto.SelfieImage = selfieResult.AsT0;
                dataReadDto.SelfieImageType = await _fileService.GetFilePropertyNameById(Guid.Parse(selfieId));
            }
            return dataReadDto;
        }

        public async Task<OneOf<string, Response>> GetIdentifierIdByCompleteIdentityLink(Guid linkId)
        {
            var link = await _linksUnitOfWork
                .ReadByIdAsync(linkId);
            if (link is not null) return link.TokenOrLink;
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LinkExpired);
        }

        public async Task<Response> SetupIncompleteIdentificationDataForIndividual(IncompleteIdentificationForCreateDto createDto, Guid linkId)
        {
            var linkRec = await _linksUnitOfWork
                .ReadRecordByExpressionAsync(l => l.Id == linkId);

            if (linkRec is not null)
            {
                var checkExpiredLink = DateTime.UtcNow - linkRec.CreatedAt;
                if (checkExpiredLink.TotalDays >= 2)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LinkExpired);
                var userIdFromToken = _currentUser.GetUserId();
                var identificationId = Guid.Parse(linkRec.TokenOrLink);
                var identification = await _identificationUnitOfWork.ReadRecordByExpressionAsync(i => i.Id == identificationId);
                if (userIdFromToken != identification.ApplicationUserId)
                    return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
                if (identification.IdentityImageId != null && identification.SelfieImageId != null)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.IdentificationCompleted);
                if (createDto.IdentityImageFile?.FileDetails is not null)
                {
                    var identityImageFileResult = await _fileService
                            .UploadFileAsync(createDto.IdentityImageFile, false);
                    if (identityImageFileResult.IsT1)
                        return identityImageFileResult.AsT1;
                    identification.IdentityImageId = _dataProtector.Protect(identityImageFileResult.AsT0.Id.ToString());
                }
                if (createDto.SelfieImageFile?.FileDetails is not null)
                {
                    var selfieImageFileResult = await _fileService
                    .UploadFileAsync(createDto.SelfieImageFile, false);
                    if (selfieImageFileResult.IsT1)
                        return selfieImageFileResult.AsT1;
                    identification.SelfieImageId = _dataProtector.Protect(selfieImageFileResult.AsT0.Id.ToString());
                }
                var practiceName = await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identificationId, i => i.Entity.Name);
                if (practiceName is null || practiceName == string.Empty)
                {
                    var user = await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identificationId, i => i.ApplicationUser);
                    var userNameFormat = new NamingFormatter()
                    {
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        NamingFormatterType = "FL"
                    };
                    practiceName = userNameFormat.ToString();
                }
                var updatedIdentification = await _identificationUnitOfWork.UpdateAsync(identification);
                bool trackDueDiligenceRec = false;
                var isProviderDataCompleted = await _identificationUnitOfWork
               .IsRecordExistByExpressionAsync(i => i.Id == identificationId
                    && i.ModelType == EntityType.Individual
                    && i.SelfieImageId != null && i.IdentityImageId != null);

                var checkDueDiligenceRec = await _dueDiligenceUnitOfWork
                    .IsRecordExistByExpressionAsync(d => d.IdentificationId == identificationId);

                if (!checkDueDiligenceRec && isProviderDataCompleted)
                    trackDueDiligenceRec = true;
                else if (checkDueDiligenceRec)
                {
                    var reDiligence = await _dueDiligenceUnitOfWork
                        .GetSelectedColumnsByCondition(d => d.IdentificationId == identificationId, d => d.IsReDueDiligence);
                    var checkApprovedOrDenyRec = await _dueDiligenceUnitOfWork
                        .IsRecordExistByExpressionAsync(d => d.IdentificationId == identificationId && (d.Status == Status.Approved || d.Status == Status.Denied) && !d.IsReDueDiligence);
                    if (checkApprovedOrDenyRec)
                        trackDueDiligenceRec = false;
                    else
                        trackDueDiligenceRec = !reDiligence;
                }
                if (updatedIdentification.IdentityImageId != null && updatedIdentification.SelfieImageId != null)
                {
                    await CreateDueDiligenceRecordAsync(updatedIdentification.Id, trackDueDiligenceRec);
                    await SendNewSetupRequestEmailToSystemAdmins(practiceName, trackDueDiligenceRec);
                }
                var providerConnectionId = await _userService.GetUserConnectionId(userIdFromToken);
                await _notify.Clients.Client(providerConnectionId).NotifyProviderTracking(new ProviderTrackingNotification
                {
                    NotifyTo = userIdFromToken,
                    Action = Constants.RefreshToken
                });
                await MarkCaptureIdentitySessionsAsExpiredAsync(userIdFromToken, null);
                await _linksUnitOfWork.DeleteAsync(linkId);
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.IdentityProvider));
            }
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LinkExpired);
        }

        public async Task<OneOf<AssignDueDiligenceForReadDto, Response>> AssignDueDiligenceAsync(AssignDueDiligenceForCreateDto dto, bool isNew)
        {
            if (dto.IdentifierId != Guid.Parse(_currentUser.GetIdentifierId()))
            {
                var identifierUserId = await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == dto.IdentifierId && i.ModelType == EntityType.Individual, i => i.ModelId);
                var idsSecurityCheck = await _entityUserUnitOfWork.IsRecordExistByExpressionAsync(eu => eu.ApplicationUserId == identifierUserId && eu.EntityId == Guid.Parse(_currentUser.GetEntityId()));
                if (!idsSecurityCheck)
                    return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);
            }

            var result = await _genericService.GetRecordExist(_identificationUnitOfWork, i => i.Id == dto.IdentifierId);
            if (result.IsT1)
                return result.AsT1;
            var identificationRecord = result.AsT0;
            if (identificationRecord.ModelType == EntityType.Individual && dto.NPIs == null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NpiIsRequired);
            if (dto.NPIs != null && dto.NPIs.Count > 0)
            {
                var checkDuplicateNPI = await HasDuplicateNPINumbers(dto.NPIs);
                if (checkDuplicateNPI.IsT1)
                    return checkDuplicateNPI.AsT1;
            }
            if (identificationRecord.ModelType == EntityType.Individual)
            {
                List<Guid>? stateIds = dto.MedicalLicenses.Select(medicalLicense => medicalLicense.StateId).ToList();
                var ExistingStateResponse = await CheckExistingRecordsForStateId(stateIds);
                if (ExistingStateResponse is not null)
                    return ExistingStateResponse;

                var checkDuplicateRecord = await HasDuplicateLicenseNumbers(dto.MedicalLicenses);
                if (checkDuplicateRecord.IsT1)
                    return checkDuplicateRecord.AsT1;
            }

            List<int> taxonomyIds = dto.AssignTaxonomies.Select(assignTaxonomy => assignTaxonomy.TaxonomyId).ToList();

            var ExistingTaxonomyResponse = await CheckExistingRecordsForTaxonomyId(taxonomyIds);
            if (ExistingTaxonomyResponse is not null)
                return ExistingTaxonomyResponse;

            var npis = dto.NPIs.Adapt<List<NPIsForCreateDto>>();
            var medicalLicenses = dto.MedicalLicenses.Adapt<List<MedicalLicenseForCreateDto>>();
            var assignTaxonomies = dto.AssignTaxonomies.Adapt<List<AssignTaxonomiesForCreateDto>>();

            if (identificationRecord.ModelType == EntityType.Individual)
            {
                dto.EntityType = EntityType.Individual;
                return await AssignDueDiligenceForIndividual(dto.IdentifierId, npis, medicalLicenses, assignTaxonomies,
                    isNew);
            }
            else
            {
                dto.EntityType = EntityType.Group;
                return await AssignDueDiligenceForEntity(dto.IdentifierId, npis, dto.TaxID, assignTaxonomies, isNew);
            }
        }

        public async Task<OneOf<DueDiligenceDataForReadDto, Response>> GetAssignedDueDiligenceDataByEntityId(Guid entityId)
        {
            var entity = await _entityService.GetEntityByIdAsync(entityId);
            if (entity.IsT1)
                return entity.AsT1;
            var entityRecord = entity.AsT0;

            var identificationresult = await _genericService.GetRecordExist(_identificationUnitOfWork, i => i.EntityId == entityId);
            if (identificationresult.IsT1)
                return identificationresult.AsT1;
            var identificationRecord = identificationresult.AsT0;

            var npis = await _NPIsUnitOfWork.GetAllNPIsByIdentifierId(identificationRecord.Id);
            var assignedTaxonomies = await _assignTaxonomiesUnitOfWork.GetAllAssignedTaxonomiesByIdentifierId(identificationRecord.Id);

            foreach (var assignedtaxonomy in assignedTaxonomies)
            {
                var taxonomy = await _taxonomiesUnitOfWork.GetTaxonomyByIdAsync(assignedtaxonomy.TaxonomyId);
                assignedtaxonomy.Label = taxonomy.Label;
                assignedtaxonomy.Code = taxonomy.Code;
                assignedtaxonomy.Description = taxonomy.Description;
            }

            if (identificationRecord.ModelType == EntityType.Individual)
            {
                var medicalLicenses = await _medicalLicenseUnitOfWork.GetAllMedicalLicensesByIdentifierId(identificationRecord.Id);
                var identityImage = new FileBase64ReadDto();
                var identityImageType = string.Empty;
                if (identificationRecord?.IdentityImageId is not null)
                {
                    var identityId = _dataProtector.Unprotect(identificationRecord.IdentityImageId);
                    var identityImgResult = await _fileService.GetFileBase64Async(Guid.Parse(identityId));
                    if (identityImgResult.IsT0)
                        identityImage = identityImgResult.AsT0;
                    identityImageType = await _fileService.GetFilePropertyNameById(Guid.Parse(identityId));
                }
                var selfieImage = new FileBase64ReadDto();
                if (identificationRecord?.SelfieImageId is not null)
                {
                    var selfieId = _dataProtector.Unprotect(identificationRecord.SelfieImageId);
                    var selfieResult = await _fileService.GetFileBase64Async(Guid.Parse(selfieId));
                    if (selfieResult.IsT0)
                        selfieImage = selfieResult.AsT0;
                }
                return new DueDiligenceDataForReadDto
                {
                    IdentifierId = identificationRecord.Id,
                    TaxID = identificationRecord.TaxID,
                    IdentityImage = identityImage,
                    IdentityImageType = identityImageType,
                    SelfieImage = selfieImage,
                    EntityData = entityRecord,
                    AssignedNpis = npis,
                    AssignedTaxonomies = assignedTaxonomies,
                    AssignedMedicalLicenses = medicalLicenses
                };
            }
            else
            {
                return new DueDiligenceDataForReadDto { IdentifierId = identificationRecord.Id, TaxID = identificationRecord.TaxID, EntityData = entityRecord, AssignedNpis = npis, AssignedTaxonomies = assignedTaxonomies };
            }
        }

        public async Task<Response> UpdateAssignedDueDiligenceByIdentifierId(Guid identifierId, DueDiligenceDataForUpdateDto dto)
        {
            var result = await _genericService.GetRecordExist(_identificationUnitOfWork, i => i.Id == identifierId);
            if (result.IsT1)
                return result.AsT1;
            var identificationRecord = result.AsT0;
            var entityPrincipleAddress = new OneOf<Addresses, Response>();
            var entity = new OneOf<EntityForDetailedReadDto, Response>();
            var entityPrincipleAddressrow = new Addresses();
            if (identificationRecord.EntityId != Guid.Empty)
            {
                entity = await _entityService.GetEntityByIdAsync((Guid)identificationRecord.EntityId);
                if (entity.IsT1)
                    return entity.AsT1;

                entityPrincipleAddress = await _genericService.GetRecordExist(_addressesUnitOfWork, i => i.Id == entity.AsT0.EntityPrincipalAddress.BaseId);
                if (entityPrincipleAddress.IsT1)
                    return entityPrincipleAddress.AsT1;

                entityPrincipleAddressrow = entityPrincipleAddress.AsT0;
                entityPrincipleAddressrow.Id = entityPrincipleAddress.AsT0.Id;
            }
            if (identificationRecord.ModelType == EntityType.Group)
            {
                var dataChangedCheckResult = await CheckGroupDueDiligenceDataChanged(identifierId, dto, identificationRecord, entity.AsT0, entityPrincipleAddressrow);
                if (dataChangedCheckResult.IsT1)
                    return dataChangedCheckResult.AsT1;
                dto.IsDueDiligenceDataChanged = dataChangedCheckResult.AsT0;
                if (!dto.IsDueDiligenceDataChanged)
                {
                    var entityrecord = await _genericService.GetRecordExist(_entityUnitOfWork, a => a.Id == (Guid)identificationRecord.EntityId);
                    if (entityrecord.IsT1)
                        return entityrecord.AsT1;
                    if (dto.EntityData.EntityImageFile?.FileDetails is not null)
                    {
                        var entityImageFile = await _fileService.UploadFileAsync(dto.EntityData.EntityImageFile, true);
                        if (entityImageFile.IsT1)
                            return entityImageFile.AsT1;
                        entityrecord.AsT0.EntityImage = entityImageFile.AsT0.Id;
                    }
                    if (dto.EntityData.EntityImageFile?.FileDetails is null && dto.EntityData.EntityImageFile?.FileType == 0 && entityrecord.AsT0.EntityImage is not null)
                    {
                        await _fileService.DeleteFileById((Guid)entityrecord.AsT0.EntityImage);
                        entityrecord.AsT0.EntityImage = null;
                    }
                    entityrecord.AsT0.Description = dto.EntityData.Description;
                    entityrecord.AsT0.DoingBusinessAsName = dto.EntityData.DoingBusinessAsName;
                    entityrecord.AsT0.Name = dto.EntityData.Name;
                    entityrecord.AsT0.TechnicalSupportName = dto.EntityData.TechnicalSupportName;
                    entityrecord.AsT0.TechnicalSupportEmail = dto.EntityData.TechnicalSupportEmail;
                    entityrecord.AsT0.TechnicalSupportPhoneNumber = dto.EntityData.TechnicalSupportPhoneNumber;

                    var updated = await _entityUnitOfWork.UpdateAsync(entityrecord.AsT0);

                    return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.BasicData));
                }
                if (dto.NPIs is null || dto.NPIs.Count == 0)
                {
                    var existingRecordsForNPINumber = await CheckExistingRecordsForNPINumber(null, dto.Identification.TaxID, identifierId, false);
                    if (existingRecordsForNPINumber is not null)
                        return existingRecordsForNPINumber;
                }
                else
                {
                    foreach (var npi in dto.NPIs)
                    {
                        var mappedNpi = npi.Adapt<NPIs>();
                        mappedNpi.IdentifierId = identifierId;
                        var existingRecordsForNPINumber = await CheckExistingRecordsForNPINumber(mappedNpi.NpiNumber, dto.Identification.TaxID, identifierId, false);
                        if (existingRecordsForNPINumber is not null)
                            return existingRecordsForNPINumber;
                    }
                }
                var editedGroupPractice = await EditGroupPractice(identificationRecord, entity.AsT0, entityPrincipleAddressrow, dto);
                if (editedGroupPractice.IsT1)
                    return editedGroupPractice.AsT1;
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Verification));
            }
            else
            {
                if (!dto.IsDueDiligenceDataChanged)
                {
                    var entityrecord = await _genericService.GetRecordExist(_entityUnitOfWork, a => a.Id == (Guid)identificationRecord.EntityId);
                    if (entityrecord.IsT1)
                        return entityrecord.AsT1;
                    if (dto.EntityData.EntityImageFile?.FileDetails is not null)
                    {
                        var entityImageFile = await _fileService.UploadFileAsync(dto.EntityData.EntityImageFile, true);
                        if (entityImageFile.IsT1)
                            return entityImageFile.AsT1;
                        entityrecord.AsT0.EntityImage = entityImageFile.AsT0.Id;
                    }
                    if (dto.EntityData.EntityImageFile?.FileDetails is null && dto.EntityData.EntityImageFile?.FileType == 0 && entityrecord.AsT0.EntityImage is not null)
                    {
                        await _fileService.DeleteFileById((Guid)entityrecord.AsT0.EntityImage);
                        entityrecord.AsT0.EntityImage = null;
                    }

                    var updated = await _entityUnitOfWork.UpdateAsync(entityrecord.AsT0);

                    return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.BasicData));
                }

                var editedIndividualPractice = await EditIndividualPractice(identificationRecord, entityPrincipleAddressrow, dto);
                if (editedIndividualPractice.IsT1)
                    return editedIndividualPractice.AsT1;
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Verification));
            }
        }

        private async Task<OneOf<bool, Response>> CheckGroupDueDiligenceDataChanged(Guid identifierId, DueDiligenceDataForUpdateDto dto, Identifications identificationRecord, EntityForDetailedReadDto entity, Addresses entityPrincipleAddressrow)
        {
            if (dto.Identification.TaxID != identificationRecord.TaxID)
                return true;

            var dtoEntityPrincipalAddress = dto.EntityData.EntityPrincipalAddress;
            if (entityPrincipleAddressrow.LineOne != dtoEntityPrincipalAddress.LineOne || entityPrincipleAddressrow.LineTwo != dtoEntityPrincipalAddress.LineTwo ||
                entityPrincipleAddressrow.State != dtoEntityPrincipalAddress.State || entityPrincipleAddressrow.ZipCode != dtoEntityPrincipalAddress.ZipCode ||
                entityPrincipleAddressrow.City != dtoEntityPrincipalAddress.City)
                return true;

            var registeredAgentAddressResult = await _genericService.GetRecordExist(_addressesUnitOfWork, i => i.Id == entity.RegisteredAgentAddress.BaseId);
            if (registeredAgentAddressResult.IsT1)
                return registeredAgentAddressResult.AsT1;
            var registeredAgentAddressRecord = registeredAgentAddressResult.AsT0;

            var dtoRegisteredAgentAddress = dto.EntityData.RegisteredAgentAddress;
            if (registeredAgentAddressRecord.LineOne != dtoRegisteredAgentAddress.LineOne || registeredAgentAddressRecord.LineTwo != dtoRegisteredAgentAddress.LineTwo ||
                registeredAgentAddressRecord.State != dtoRegisteredAgentAddress.State || registeredAgentAddressRecord.ZipCode != dtoRegisteredAgentAddress.ZipCode ||
                registeredAgentAddressRecord.City != dtoRegisteredAgentAddress.City)
                return true;

            var oldNpis = await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identifierId, i => i.Npis);
            var originalNpiNumbers = oldNpis.Select(npi => npi.NpiNumber).ToHashSet();
            var dtoNpiNumbers = dto.NPIs.Select(npi => npi.NpiNumber).ToHashSet();

            if (!originalNpiNumbers.SetEquals(dtoNpiNumbers))
                return true;

            var oldTaxonomies = await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identifierId, i => i.AssignTaxonomies);
            var oldTaxonomiesIds = oldTaxonomies.Select(taxo => taxo.TaxonomyId).ToHashSet();
            var dtoTaxonomiesIds = dto.AssignTaxonomies.Select(taxo => taxo.TaxonomyId).ToHashSet();

            if (!oldTaxonomiesIds.SetEquals(dtoTaxonomiesIds))
                return true;
            if (!oldTaxonomies.Where(ot => ot.IsPrimary).Select(ot => ot.TaxonomyId).SequenceEqual(dto.AssignTaxonomies.Where(ot => ot.IsPrimary).Select(ot => ot.TaxonomyId)))
                return true;
            return false;
        }

        public async Task<Response> VerifyProvider(string userId, IndividualVerificationForCreateDto dto)
        {
            var idsSecurityCheck = await _entityUserUnitOfWork.IsRecordExistByExpressionAsync(eu => eu.ApplicationUserId == userId && eu.EntityId == Guid.Parse(_currentUser.GetEntityId()));
            if (!idsSecurityCheck && userId != dto.Identification.ApplicationUserId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var user = await _genericService.GetUserById(userId, true);
            if (user.IsT1)
                return user.AsT1;
            var userRecord = user.AsT0;

            var checkIfTheUserHasVerification = await _identificationUnitOfWork.IsRecordExistByExpressionAsync(i => i.ModelId == userRecord.Id && i.ModelType == EntityType.Individual);
            if (checkIfTheUserHasVerification) return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrong);

            var existingRecordsForTaxId = await CheckExistingRecordsForTaxId(dto.Identification.TaxID, Guid.Empty);
            if (existingRecordsForTaxId is not null)
                return existingRecordsForTaxId;
            var npis = dto.NPIs.Adapt<List<NPIsForCreateDto>>();
            var checkDuplicateNPI = await HasDuplicateNPINumbers(npis);
            if (checkDuplicateNPI.IsT1)
                return checkDuplicateNPI.AsT1;
            foreach (var npi in npis)
            {
                var npiResponse = string.Format(ResponseMessages.ThisNpiRecordIsAlreadyExisted, npi.NpiNumber);
                var result = await _genericService.CheckRecordExist(_NPIsUnitOfWork,
                    t => t.NpiNumber == npi.NpiNumber, npiResponse, true);
                if (result is not null)
                    return result;
            }

            List<Guid>? stateIds = dto.MedicalLicenses.Select(medicalLicense => medicalLicense.StateId).ToList();
            var ExistingStateResponse = await CheckExistingRecordsForStateId(stateIds);
            if (ExistingStateResponse is not null)
                return ExistingStateResponse;

            var medicalLicenses = dto.MedicalLicenses.Adapt<List<MedicalLicenseForCreateDto>>();

            var checkDuplicateRecord = await HasDuplicateLicenseNumbers(medicalLicenses);
            if (checkDuplicateRecord.IsT1)
                return checkDuplicateRecord.AsT1;
            foreach (var medicalLicense in medicalLicenses)
            {
                var medicalLicenceResponse = string.Format(ResponseMessages.ThisMedicalLicenseRecordIsAlreadyExisted, medicalLicense.LicenseNumber);
                var result = await _genericService.CheckRecordExist(_medicalLicenseUnitOfWork,
                    t => t.LicenseNumber == medicalLicense.LicenseNumber, medicalLicenceResponse, true);
                if (result is not null)
                    return result;
            }
            List<int> taxonomyIds = dto.AssignTaxonomies.Select(assignTaxonomy => assignTaxonomy.TaxonomyId).ToList();

            var ExistingTaxonomyResponse = await CheckExistingRecordsForTaxonomyId(taxonomyIds);
            if (ExistingTaxonomyResponse is not null)
                return ExistingTaxonomyResponse;

            var identification = dto.Identification.Adapt<Identifications>();
            identification.ModelType = EntityType.Individual;
            identification.ModelId = userId;
            identification.EntityId = null;
            if (dto?.Identification?.IdentityImageFile.FileDetails is not null)
            {
                var imageExtensionsResult = await _genericService.CheckImagesExtensions(dto?.Identification?.IdentityImageFile.FileDetails);
                if (imageExtensionsResult is not null)
                    return imageExtensionsResult;
                var identityImageFileResult = await _fileService
                .UploadFileAsync(dto.Identification.IdentityImageFile, false);
                if (identityImageFileResult.IsT1)
                    return identityImageFileResult.AsT1;
                identification.IdentityImageId = _dataProtector.Protect(identityImageFileResult.AsT0.Id.ToString());
            }
            if (dto?.Identification?.SelfieImageFile.FileDetails is not null)
            {
                var selfieImageFileResult = await _fileService
                .UploadFileAsync(dto.Identification.SelfieImageFile, false);
                if (selfieImageFileResult.IsT1)
                    return selfieImageFileResult.AsT1;
                identification.SelfieImageId = _dataProtector.Protect(selfieImageFileResult.AsT0.Id.ToString());
            }
            identification.ApplicationUserId = userId;
            var createdIdentification = await _identificationUnitOfWork.CreateAsync(identification);
            await MarkCaptureIdentitySessionsAsExpiredAsync(userId, null);
            var assignedTaxonomies = dto.AssignTaxonomies.Adapt<List<AssignTaxonomiesForCreateDto>>();
            var createdAssignDueDiligence = await AssignDueDiligenceForIndividual(createdIdentification.Id, npis, medicalLicenses, assignedTaxonomies, true);

            if (createdAssignDueDiligence.IsT1)
                return createdAssignDueDiligence.AsT1;
            var primaryAddress = dto.PrimaryAddress.Adapt<Addresses>();
            var createdprimaryAddres = await _addressesUnitOfWork.CreateAsync(primaryAddress);
            var providerLocation = new Locations()
            {
                ProviderId = createdIdentification.ApplicationUserId,
                AddressId = createdprimaryAddres.Id,
                EntityId = null,
                IsEnabled = true,
                Name = "Home Address",
            };
            var createdLcoation = await _locationUnitOfWork.CreateAsync(providerLocation);
            await _userNotificationsService
                .CreateProviderNotifications(userId);
            var tokenEntityId = Guid.Parse(_currentUser
                .GetEntityId());

            var entityUserId = await _entityUserUnitOfWork
                .GetSelectedColumnsByCondition(eu => eu.ApplicationUserId == userId
                && eu.EntityId == tokenEntityId
                && eu.IsEnabled, eu => eu.Id);

            await _entityUserNotificationsService
                .CreateProviderNotificationsInPractice(entityUserId);
            if (dto?.Identification?.SelfieImageFile.FileDetails is null || dto?.Identification?.IdentityImageFile.FileDetails is null)
            {
                var userIdFromToken = _currentUser.GetUserId();
                if (userIdFromToken != userId)
                {
                    var providerConnectionId = await _userService.GetUserConnectionId(userId);
                    await _notify.Clients.Client(providerConnectionId).NotifyProviderTracking(new ProviderTrackingNotification
                    {
                        NotifyTo = userId,
                        Action = Constants.RefreshToken
                    });
                }
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.VerificationIncomplete);
            }
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Created(ResponseMessages.Verification));
        }

        public async Task<OneOf<IndividualVerificationForReadDto, Response>> GetVerifyProviderData(Guid id)
        {
            var identifierUserId = await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == id && i.ModelType == EntityType.Individual, i => i.ModelId);
            var idsSecurityCheck = await _entityUserUnitOfWork.IsRecordExistByExpressionAsync(eu => eu.ApplicationUserId == identifierUserId && eu.EntityId == Guid.Parse(_currentUser.GetEntityId()));

            if (identifierUserId is null)
                idsSecurityCheck = await _entityUserUnitOfWork.IsRecordExistByExpressionAsync(eu => eu.ApplicationUserId == id.ToString() && eu.EntityId == Guid.Parse(_currentUser.GetEntityId()));

            if (!idsSecurityCheck)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var identificationResult = new OneOf<Identifications, Response>();
            var tokenIdentifierId = _currentUser.GetIdentifierId();
            if (tokenIdentifierId != id.ToString())
            {
                var userExist = await _genericService.CheckUserExistsById(id.ToString());
                if (userExist is not null)
                    return userExist;
                identificationResult = await _genericService.GetRecordExist(_identificationUnitOfWork, i => i.ModelId == id.ToString() && i.ModelType == EntityType.Individual);
            }
            else
                identificationResult = await _genericService.GetRecordExist(_identificationUnitOfWork, i => i.Id == id && i.ModelType == EntityType.Individual);

            if (identificationResult.IsT1)
                return identificationResult.AsT1;
            var identificationRecord = identificationResult.AsT0;

            var npis = await _NPIsUnitOfWork.GetAllNPIsByIdentifierId(identificationRecord.Id);
            var assignedTaxonomies = await _assignTaxonomiesUnitOfWork.GetAllAssignedTaxonomiesByIdentifierId(identificationRecord.Id);

            foreach (var assignedtaxonomy in assignedTaxonomies)
            {
                var taxonomy = await _taxonomiesUnitOfWork.GetTaxonomyByIdAsync(assignedtaxonomy.TaxonomyId);
                assignedtaxonomy.Label = taxonomy.Label;
                assignedtaxonomy.Code = taxonomy.Code;
                assignedtaxonomy.Description = taxonomy.Description;
            }

            var medicalLicenses = await _medicalLicenseUnitOfWork.GetAllMedicalLicensesByIdentifierId(identificationRecord.Id);

            var providerVerificationDto = new IndividualVerificationForReadDto();
            identificationRecord.Adapt(providerVerificationDto.Identification);
            providerVerificationDto.IdentifierId = identificationRecord.Id;
            if (identificationRecord?.IdentityImageId is not null)
            {
                var identityId = _dataProtector.Unprotect(identificationRecord.IdentityImageId);
                var identityImgResult = await _fileService.GetFileBase64Async(Guid.Parse(identityId));
                if (identityImgResult.IsT0)
                    providerVerificationDto.Identification.IdentityImage = identityImgResult.AsT0;
                providerVerificationDto.Identification.IdentityImageType = await _fileService.GetFilePropertyNameById(Guid.Parse(identityId));
            }
            if (identificationRecord?.SelfieImageId is not null)
            {
                var selfieId = _dataProtector.Unprotect(identificationRecord.SelfieImageId);
                var selfieResult = await _fileService.GetFileBase64Async(Guid.Parse(selfieId));
                if (selfieResult.IsT0)
                    providerVerificationDto.Identification.SelfieImage = selfieResult.AsT0;
            }

            providerVerificationDto.NPIs = npis;
            providerVerificationDto.AssignTaxonomies = assignedTaxonomies;
            providerVerificationDto.MedicalLicenses = medicalLicenses;
            var address = new AddressesForReadDto();
            var location = await _locationUnitOfWork.ReadRecordByExpressionAsync(l => l.ProviderId == id.ToString() && l.EntityId == null);
            if (location is not null)
            {
                address = await _addressesUnitOfWork.GetAddressDetailsByAddressIdAsync(location.AddressId);
                providerVerificationDto.PrimaryAddress = address.Adapt(providerVerificationDto.PrimaryAddress);
            }
            var entity = new Entity();
            if (identificationRecord?.EntityId != null)
            {
                entity = await _entityUnitOfWork.ReadByIdAsync((Guid)identificationRecord.EntityId);
                if (entity is not null)
                {
                    address = await _addressesUnitOfWork.GetAddressDetailsByAddressIdAsync(entity.EntityPrincipalAddressId);
                    providerVerificationDto.PrimaryAddress = address.Adapt(providerVerificationDto.PrimaryAddress);
                    if (entity?.EntityImage is not null)
                    {
                        var entityImageResult = await _fileService.GetFileAsync((Guid)entity.EntityImage);
                        if (entityImageResult.IsT0)
                            providerVerificationDto.EntityImage = entityImageResult.AsT0;
                    }
                    providerVerificationDto.Description = entity.Description;
                    providerVerificationDto.TechnicalSupportName = entity.TechnicalSupportName;
                    providerVerificationDto.TechnicalSupportPhoneNumber = entity.TechnicalSupportPhoneNumber;
                    providerVerificationDto.TechnicalSupportEmail = entity.TechnicalSupportEmail;
                }
            }

            return providerVerificationDto;
        }

        public async Task<Response> EditIndividual(Guid identifierId, IndividualVerificationForUpdateDto dto)
        {
            // ---------------------------------------------
            // Step 1: Fetch initial user and entity data
            var userData = await _identificationUnitOfWork.GetSelectedColumnsByCondition(
                i => i.Id == identifierId && i.ModelType == EntityType.Individual,
                i => new { i.ModelId, i.ApplicationUserId });

            var identifierUserId = userData.ModelId;
            var applicationUserId = userData.ApplicationUserId;

            // Fetch all related entity user IDs for this application user
            var entityUserIds = await _entityUserUnitOfWork
                .GetSelectedColumnsByConditionToListAsync(eu => eu.ApplicationUserId == applicationUserId, eu => eu.Id);

            // ---------------------------------------------
            // Step 2: Security checks
            var idsSecurityCheck = await _entityUserUnitOfWork.IsRecordExistByExpressionAsync(
                eu => eu.ApplicationUserId == identifierUserId && eu.EntityId == Guid.Parse(_currentUser.GetEntityId()));

            if (!idsSecurityCheck && identifierUserId != dto.Identification.ApplicationUserId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var isReDueDiligenced = await _dueDiligenceUnitOfWork.GetSelectedColumnsByCondition(
                dd => dd.IdentificationId == identifierId, dd => dd.IsReDueDiligence);

            if (isReDueDiligenced && identifierUserId != _currentUser.GetUserId())
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            // ---------------------------------------------
            // Step 3: Get identification record and prepare local objects
            var result = await _genericService.GetRecordExist(_identificationUnitOfWork, i => i.Id == identifierId);
            if (result.IsT1)
                return result.AsT1;

            var identificationRecord = result.AsT0;

            var updatedIdentification = new Identifications();
            var createdDueDiligenceDto = new AssignDueDiligenceForReadDto();
            var addressRec = new Addresses();
            var updatedAddress = new Addresses();
            var updatedEntity = new Entity();
            var entityImage = string.Empty;

            // ---------------------------------------------
            // Step 4: Check for data changes affecting due diligence
            var dataChangedCheckResult = await CheckIndividualDueDiligenceDataChanged(identifierId, dto, identificationRecord);
            if (dataChangedCheckResult.IsT1)
                return dataChangedCheckResult.AsT1;

            dto.IsDueDiligenceDataChanged = dataChangedCheckResult.AsT0;

            // ---------------------------------------------
            // Step 5: If no due diligence data change, only handle basic entity updates
            if (!dto.IsDueDiligenceDataChanged && identificationRecord.EntityId is not null)
            {
                var updatedEntityResult = await HandleEntityData(identificationRecord, dto);
                if (updatedEntityResult.IsT1)
                    return updatedEntityResult.AsT1;
                else
                    updatedEntity = updatedEntityResult.AsT0;

                // Handle entity image retrieval
                if (updatedEntity?.EntityImage is not null)
                {
                    var entityImageResult = await _fileService.GetFileAsync((Guid)updatedEntity.EntityImage);
                    if (entityImageResult.IsT0)
                        entityImage = entityImageResult.AsT0;
                }

                // Return after updating basic data only
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.BasicData));
            }

            // ---------------------------------------------
            // Step 6: If due diligence data changed, perform full provider revalidation
            if (dto.IsDueDiligenceDataChanged)
            {
                // ------------ 6.1 Update related teams and providers ------------
                foreach (var id in entityUserIds)
                {
                    // Check all teams associated with current provider
                    var teamIds = await _teamsEntityUsersUnitOfWork
                        .GetSelectedColumnsByConditionToListAsync(teu => teu.EntityUserId == id, teu => teu.TeamId);

                    if (teamIds.Any())
                    {
                        var teamsWithProviderFlag = new List<Guid>();

                        // Find teams where ProviderExists = true
                        foreach (var teamId in teamIds)
                        {
                            var team = await _teamsUnitOfWork.ReadByIdAsync(teamId);
                            if (team != null && team.ProviderExists)
                                teamsWithProviderFlag.Add(teamId);
                        }

                        // If any such teams exist, check if they still have active providers
                        if (teamsWithProviderFlag.Any())
                        {
                            foreach (var teamId in teamsWithProviderFlag)
                            {
                                var teamMembersIds = await _teamsEntityUsersUnitOfWork
                                    .GetSelectedColumnsByConditionToListAsync(teu => teu.TeamId == teamId, teu => teu.EntityUserId);

                                var teamProviderIds = await _entityUserUnitOfWork
                                    .GetSelectedColumnsByConditionToListAsync(
                                        eu => teamMembersIds.Contains(eu.Id) && eu.IsProvider,
                                        eu => eu.Id);

                                // If no providers remain, update team status and notify users
                                if (!teamProviderIds.Any())
                                {
                                    var team = await _teamsUnitOfWork.ReadByIdAsync(teamId);
                                    team.ProviderExists = false;
                                    await _teamsUnitOfWork.UpdateAsync(team);

                                    var notification = new UserTeamsProviderNotification
                                    {
                                        NotifyTo = team.EntityId.ToString(),
                                        Action = "RefreshToken"
                                    };

                                    var teamEntityUserIds = await _teamsEntityUsersUnitOfWork
                                        .GetSelectedColumnsByConditionToListAsync(teu => teu.TeamId == team.Id, teu => teu.EntityUserId);

                                    var applicationUserIds = await _entityUserUnitOfWork
                                        .GetSelectedColumnsByConditionToListAsync(eu => teamEntityUserIds.Contains(eu.Id), eu => eu.ApplicationUserId);

                                    foreach (var userId in applicationUserIds)
                                    {
                                        var userConnectionId = await _userService.GetUserConnectionId(userId.ToString());
                                        await _notify.Clients.Client(userConnectionId).NotifyTeamTracking(notification);
                                    }
                                }
                            }
                        }
                    }
                }

                // ------------ 6.2 Validate NPI, Tax ID, Licenses ------------
                var existingRecordsForTaxId = await CheckExistingRecordsForTaxId(dto.Identification.TaxID, identifierId);
                if (existingRecordsForTaxId is not null)
                    return existingRecordsForTaxId;

                foreach (var npi in dto.NPIs)
                {
                    var mappedNpi = npi.Adapt<NPIs>();
                    mappedNpi.IdentifierId = identifierId;
                    var existingRecordsForNPINumber = await CheckExistingRecordsForNPINumber(
                        mappedNpi.NpiNumber, dto.Identification.TaxID, identifierId, false);
                    if (existingRecordsForNPINumber is not null)
                        return existingRecordsForNPINumber;
                }

                // Check duplicate states
                List<Guid>? stateIds = dto.MedicalLicenses.Select(medicalLicense => medicalLicense.StateId).ToList();
                var ExistingStateResponse = await CheckExistingRecordsForStateId(stateIds);
                if (ExistingStateResponse is not null)
                    return ExistingStateResponse;

                // Check duplicate license numbers
                var checkDuplicateRecord = await HasDuplicateLicenseNumbers(dto.MedicalLicenses.Adapt<List<MedicalLicenseForCreateDto>>());
                if (checkDuplicateRecord.IsT1)
                    return checkDuplicateRecord.AsT1;

                // Validate License Numbers per State
                foreach (var medicalLicense in dto.MedicalLicenses)
                {
                    var mappedMedicalLicense = medicalLicense.Adapt<MedicalLicenses>();
                    mappedMedicalLicense.IdentifierId = identifierId;
                    var existingRecordsForLicenceNumberAndStateId = await CheckExistingRecordsForLicenseNumber(
                        mappedMedicalLicense.LicenseNumber, identifierId);
                    if (existingRecordsForLicenceNumberAndStateId is not null)
                        return existingRecordsForLicenceNumberAndStateId;
                }

                // ------------ 6.3 Handle identity and selfie image updates ------------
                if (dto?.Identification?.IdentityImageFile?.FileDetails is not null)
                {
                    var imageExtensionsResult = await _genericService.CheckImagesExtensions(dto?.Identification?.IdentityImageFile?.FileDetails);
                    if (imageExtensionsResult is not null)
                        return imageExtensionsResult;

                    var identityImageResult = await _fileService.UploadFileAsync(dto.Identification.IdentityImageFile, false);
                    if (identityImageResult.IsT0)
                        identificationRecord.IdentityImageId = _dataProtector.Protect(identityImageResult.AsT0.Id.ToString());
                    else
                        return identityImageResult.AsT1;
                }

                if (dto?.Identification?.SelfieImageFile?.FileDetails is not null)
                {
                    var selfieImageResult = await _fileService.UploadFileAsync(dto.Identification.SelfieImageFile, false);
                    if (selfieImageResult.IsT0)
                        identificationRecord.SelfieImageId = _dataProtector.Protect(selfieImageResult.AsT0.Id.ToString());
                    else
                        return selfieImageResult.AsT1;
                }

                // ------------ 6.4 Handle entity & address updates ------------
                if (identificationRecord.EntityId != null)
                {
                    var updatedEntityResult = await HandleEntityData(identificationRecord, dto);
                    if (updatedEntityResult.IsT1)
                        return updatedEntityResult.AsT1;
                    else
                        updatedEntity = updatedEntityResult.AsT0;

                    var addressId = updatedEntity.EntityPrincipalAddressId;
                    if (addressId != Guid.Empty)
                    {
                        addressRec = await _addressesUnitOfWork.ReadByIdAsync(addressId);
                        addressRec = dto.PrimaryAddress.Adapt(addressRec);
                        addressRec.Id = addressId;
                        updatedAddress = await _addressesUnitOfWork.UpdateAsync(addressRec);
                    }
                }
                else
                {
                    var providerAddressId = await _locationUnitOfWork
                        .GetSelectedColumnsByCondition(l => l.ProviderId == identificationRecord.ApplicationUserId, l => l.AddressId);

                    addressRec = await _addressesUnitOfWork.ReadByIdAsync(providerAddressId);
                    addressRec = dto.PrimaryAddress.Adapt(addressRec);
                    addressRec.Id = providerAddressId;
                    updatedAddress = await _addressesUnitOfWork.UpdateAsync(addressRec);
                }

                // ------------ 6.5 Update Identification record ------------
                identificationRecord.TaxID = dto.Identification.TaxID;
                identificationRecord.ModelType = dto.Identification.ModelType;
                identificationRecord.ApplicationUserId = dto.Identification.ApplicationUserId;
                identificationRecord.EntityId = dto.Identification.EntityId == Guid.Empty ? null : dto.Identification.EntityId;
                identificationRecord.Id = identifierId;

                updatedIdentification = await _identificationUnitOfWork.UpdateAsync(identificationRecord);

                // Delete existing due diligence and prepare new data
                var npis = await _NPIsUnitOfWork.ReadRecordsByExpressionAsync(n => n.IdentifierId == identifierId);
                await DeleteDueDiligenceRecordsByIdentifierId(identifierId);

                var mappedDueDiligenceData = new AssignDueDiligenceForCreateDto
                {
                    AssignTaxonomies = dto.AssignTaxonomies.Adapt<List<AssignTaxonomiesForCreateDto>>(),
                    NPIs = dto.NPIs.Adapt<List<NPIsForCreateDto>>(),
                    IdentifierId = identificationRecord.Id,
                    MedicalLicenses = dto.MedicalLicenses.Adapt<List<MedicalLicenseForCreateDto>>()
                };

                // ------------ 6.6 Check if new due diligence record should be tracked ------------
                bool trackDueDiligenceRec = false;

                var isProviderDataCompleted = await _identificationUnitOfWork.IsRecordExistByExpressionAsync(i =>
                    i.Id == identifierId &&
                    i.ModelType == EntityType.Individual &&
                    i.SelfieImageId != null &&
                    i.IdentityImageId != null);

                var checkDueDiligenceRec = await _dueDiligenceUnitOfWork.IsRecordExistByExpressionAsync(d => d.IdentificationId == identifierId);

                if (!checkDueDiligenceRec && isProviderDataCompleted)
                    trackDueDiligenceRec = true;
                else if (checkDueDiligenceRec)
                {
                    var reDiligence = await _dueDiligenceUnitOfWork.GetSelectedColumnsByCondition(
                        d => d.IdentificationId == identifierId, d => d.IsReDueDiligence);

                    var checkApprovedOrDenyRec = await _dueDiligenceUnitOfWork.IsRecordExistByExpressionAsync(
                        d => d.IdentificationId == identifierId &&
                             (d.Status == Status.Approved || d.Status == Status.Denied) &&
                             !d.IsReDueDiligence);

                    trackDueDiligenceRec = !checkApprovedOrDenyRec && !reDiligence;
                }

                // ------------ 6.7 Create new due diligence assignment ------------
                var createdDueDiligence = await AssignDueDiligenceForIndividual(
                    identifierId,
                    mappedDueDiligenceData.NPIs,
                    mappedDueDiligenceData.MedicalLicenses,
                    mappedDueDiligenceData.AssignTaxonomies,
                    trackDueDiligenceRec);

                if (createdDueDiligence.IsT1)
                    return createdDueDiligence.AsT1;

                createdDueDiligenceDto = createdDueDiligence.AsT0;

                // ------------ 6.8 Reset IsBannerRead preference for all entity users ------------
                if (updatedIdentification.EntityId is not null)
                {
                    var entityUsersRec = await _entityUserUnitOfWork.ReadRecordsByExpressionAsync(eu => eu.EntityId == updatedIdentification.EntityId);
                    foreach (var entityUserRec in entityUsersRec)
                    {
                        await _entityUserPreferencesUnitOfWork.ChangeUserPreferences(new UserPreferenceForCreateOrUpdateDto
                        {
                            EntityUserId = entityUserRec.Id,
                            Key = nameof(UserPreferencesForReadDto.IsBannerRead),
                            Value = Convert.ToInt32(false).ToString()
                        });
                    }
                }

                // ------------ 6.9 Disable provider flag for certified entity users ------------
                var entityUsers = await _entityUserUnitOfWork.ReadRecordsByExpressionAsync(
                    eu => eu.ApplicationUserId == identificationRecord.ApplicationUserId && eu.IsEnabled == true && eu.IsCertified == true);

                foreach (var entityUser in entityUsers)
                    entityUser.IsProvider = false;

                await _entityUserUnitOfWork.UpdateRangeAsync(entityUsers);

                // ------------ 6.10 Finalize: mark identity capture sessions as expired ------------
                await MarkCaptureIdentitySessionsAsExpiredAsync(identificationRecord.ApplicationUserId, null);
            }

            // ---------------------------------------------
            // Step 7: Return success response
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Verification));
        }

        private async Task<OneOf<bool, Response>> CheckIndividualDueDiligenceDataChanged(Guid identifierId, IndividualVerificationForUpdateDto dto, Identifications identificationRecord)
        {
            if (dto.Identification.TaxID != identificationRecord.TaxID)
                return true;

            var primaryAddressId = identificationRecord.EntityId != null
                ? await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identifierId, i => i.Entity.EntityPrincipalAddressId)
                : await _locationUnitOfWork.GetSelectedColumnsByCondition(l => l.ProviderId == identificationRecord.ApplicationUserId, l => l.AddressId);

            var primaryAddressResult = await _genericService.GetRecordExist(_addressesUnitOfWork, i => i.Id == primaryAddressId);
            if (primaryAddressResult.IsT1)
                return primaryAddressResult.AsT1;

            var primaryAddressRecord = primaryAddressResult.AsT0;
            var dtoPrimaryAddress = dto.PrimaryAddress;

            if (primaryAddressRecord.LineOne != dtoPrimaryAddress.LineOne || primaryAddressRecord.LineTwo != dtoPrimaryAddress.LineTwo ||
                primaryAddressRecord.State != dtoPrimaryAddress.State || primaryAddressRecord.ZipCode != dtoPrimaryAddress.ZipCode ||
                primaryAddressRecord.City != dtoPrimaryAddress.City)
                return true;

            if (dto.Identification.IdentityImageFile.FileDetails != null || dto.Identification.SelfieImageFile.FileDetails != null)
                return true;

            var oldNpis = await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identifierId, i => i.Npis);
            var oldNpiNumbers = oldNpis.Select(npi => npi.NpiNumber).ToHashSet();
            var dtoNpiNumbers = dto.NPIs.Select(npi => npi.NpiNumber).ToHashSet();

            if (!oldNpiNumbers.SetEquals(dtoNpiNumbers))
                return true;

            var oldMedicalLicenses = await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identifierId, i => i.MedicalLicenses);
            var oldMedicalLicensesDictionary = oldMedicalLicenses.ToDictionary(med => med.LicenseNumber, med => med.StateId);
            var dtoMedicalLicensesDictionary = dto.MedicalLicenses.ToDictionary(med => med.LicenseNumber, med => med.StateId);

            if (!oldMedicalLicensesDictionary.Keys.ToHashSet().SetEquals(dtoMedicalLicensesDictionary.Keys.ToHashSet()))
                return true;
            else
            {
                foreach (var licenseNumber in oldMedicalLicensesDictionary.Keys)
                {
                    if (oldMedicalLicensesDictionary[licenseNumber] != dtoMedicalLicensesDictionary[licenseNumber])
                    {
                        return true;
                    }
                }
            }

            var oldTaxonomies = await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identifierId, i => i.AssignTaxonomies);
            var oldTaxonomiesIds = oldTaxonomies.Select(taxo => taxo.TaxonomyId).ToHashSet();
            var dtoTaxonomiesIds = dto.AssignTaxonomies.Select(taxo => taxo.TaxonomyId).ToHashSet();

            if (!oldTaxonomiesIds.SetEquals(dtoTaxonomiesIds))
                return true;

            if (!oldTaxonomies.Where(ot => ot.IsPrimary).Select(ot => ot.TaxonomyId).SequenceEqual(dto.AssignTaxonomies.Where(ot => ot.IsPrimary).Select(ot => ot.TaxonomyId)))
                return true;

            return false;
        }

        private async Task<OneOf<Entity, Response>> HandleEntityData(Identifications identificationRecord, IndividualVerificationForUpdateDto dto)
        {
            var entityRec = await _entityUnitOfWork.ReadByIdAsync((Guid)identificationRecord.EntityId);
            if (dto?.EntityImageFile?.FileDetails is not null)
            {
                var imageExtensionsResult = await _genericService.CheckImagesExtensions(dto.EntityImageFile.FileDetails);
                if (imageExtensionsResult is not null)
                    return imageExtensionsResult;

                var imageResult = await _fileService.UploadFileAsync(dto.EntityImageFile, true);
                if (imageResult.IsT1)
                    return imageResult.AsT1;

                entityRec.EntityImage = imageResult.AsT0.Id;
            }
            if (dto?.EntityImageFile?.FileDetails is null && dto?.EntityImageFile?.FileType == 0 && entityRec.EntityImage is not null)
            {
                await _fileService.DeleteFileById((Guid)entityRec.EntityImage);
                entityRec.EntityImage = null;
            }
            entityRec.TechnicalSupportEmail = dto.TechnicalSupportEmail;
            entityRec.TechnicalSupportName = dto.TechnicalSupportName;
            entityRec.TechnicalSupportPhoneNumber = dto.TechnicalSupportPhoneNumber;
            return await _entityUnitOfWork.UpdateAsync(entityRec);
        }

        private async Task<OneOf<DueDiligenceDataForUpdateDto, Response>> EditGroupPractice(Identifications identificationRecord, EntityForDetailedReadDto entityDto, Addresses entityPrincipleAddressrow, DueDiligenceDataForUpdateDto dto)
        {
            var registeredAgentAddress = await _genericService.GetRecordExist(_addressesUnitOfWork, i => i.Id == entityDto.RegisteredAgentAddress.BaseId);
            if (registeredAgentAddress.IsT1)
                return registeredAgentAddress.AsT1;

            var registeredAgentAddressRecord = new Addresses();
            registeredAgentAddressRecord = registeredAgentAddress.AsT0;
            registeredAgentAddressRecord.Id = registeredAgentAddress.AsT0.Id;

            entityPrincipleAddressrow.LineOne = dto.EntityData.EntityPrincipalAddress.LineOne;
            entityPrincipleAddressrow.LineTwo = dto.EntityData.EntityPrincipalAddress.LineTwo;
            entityPrincipleAddressrow.State = dto.EntityData.EntityPrincipalAddress.State;
            entityPrincipleAddressrow.City = dto.EntityData.EntityPrincipalAddress.City;
            entityPrincipleAddressrow.ZipCode = dto.EntityData.EntityPrincipalAddress.ZipCode;

            registeredAgentAddressRecord.LineOne = dto.EntityData.RegisteredAgentAddress.LineOne;
            registeredAgentAddressRecord.LineTwo = dto.EntityData.RegisteredAgentAddress.LineTwo;
            registeredAgentAddressRecord.State = dto.EntityData.RegisteredAgentAddress.State;
            registeredAgentAddressRecord.City = dto.EntityData.RegisteredAgentAddress.City;
            registeredAgentAddressRecord.ZipCode = dto.EntityData.RegisteredAgentAddress.ZipCode;

            var mappedentityData = dto.EntityData;

            var entity = await _entityUnitOfWork.ReadByIdAsync((Guid)identificationRecord.EntityId);
            entity = mappedentityData.Adapt(entity);
            entity.Id = (Guid)identificationRecord.EntityId;
            entity.CreatedAt = entity.CreatedAt;
            entity.EntityType = EntityType.Group;
            entity.EntityPrincipalAddressId = entityPrincipleAddressrow.Id;
            entity.RegisteredAgentAddressId = registeredAgentAddressRecord.Id;

            if (dto?.EntityData?.EntityImageFile?.FileDetails is not null)
            {
                var imageExtensionsResult = await _genericService.CheckImagesExtensions(dto?.EntityData?.EntityImageFile?.FileDetails);
                if (imageExtensionsResult is not null)
                    return imageExtensionsResult;
                var entityImageFile = await _fileService.UploadFileAsync(dto.EntityData.EntityImageFile, true);
                if (entityImageFile.IsT1)
                    return entityImageFile.AsT1;
                entity.EntityImage = entityImageFile.AsT0.Id;
            }
            if (dto?.EntityData?.EntityImageFile?.FileDetails is null && dto?.EntityData?.EntityImageFile?.FileType == 0 && entity.EntityImage is not null)
            {
                await _fileService.DeleteFileById((Guid)entity.EntityImage);
                entity.EntityImage = null;
            }

            entity.Description = dto.EntityData.Description;
            entity.DoingBusinessAsName = dto.EntityData.DoingBusinessAsName;

            var updated = await _entityUnitOfWork.UpdateAsync(entity);

            var updatedentityPrincipleAddress = await _addressesUnitOfWork.UpdateAsync(entityPrincipleAddressrow);
            var updatedregisteredAgentAddress = await _addressesUnitOfWork.UpdateAsync(registeredAgentAddressRecord);
            var updatedIdentification = await UpdateIdentificationDataByIdentifierId(identificationRecord.Id, dto.Identification);
            var updatedEntity = await _entityUnitOfWork.UpdateAsync(entity);

            var mappedDueDiligenceData = new AssignDueDiligenceForCreateDto();
            mappedDueDiligenceData.AssignTaxonomies = dto.AssignTaxonomies.Adapt<List<AssignTaxonomiesForCreateDto>>();
            if (dto.NPIs != null && dto.NPIs.Count > 0)
                mappedDueDiligenceData.NPIs = dto.NPIs.Adapt<List<NPIsForCreateDto>>();
            mappedDueDiligenceData.IdentifierId = identificationRecord.Id;
            mappedDueDiligenceData.TaxID = identificationRecord.TaxID;
            await DeleteDueDiligenceRecordsByIdentifierId(identificationRecord.Id);
            bool trackDueDiligenceRec = false;

            var checkDueDiligenceRec = await _dueDiligenceUnitOfWork
                .IsRecordExistByExpressionAsync(d => d.IdentificationId == identificationRecord.Id);

            if (checkDueDiligenceRec)
            {
                var reDiligence = await _dueDiligenceUnitOfWork
                    .GetSelectedColumnsByCondition(d => d.IdentificationId == identificationRecord.Id, d => d.IsReDueDiligence);
                var checkApprovedOrDenyRec = await _dueDiligenceUnitOfWork
                    .IsRecordExistByExpressionAsync(d => d.IdentificationId == identificationRecord.Id && (d.Status == Status.Approved || d.Status == Status.Denied) && !d.IsReDueDiligence);
                if (checkApprovedOrDenyRec)
                    trackDueDiligenceRec = false;
                else
                    trackDueDiligenceRec = !reDiligence;
            }
            var createdDueDiligence = await AssignDueDiligenceAsync(mappedDueDiligenceData, trackDueDiligenceRec);
            if (createdDueDiligence.IsT1)
                return createdDueDiligence.AsT1;

            var adaptedIdentification = new IdentificationFlowForUpdateDto();
            adaptedIdentification.BaseId = updatedIdentification.AsT0.BaseId;
            adaptedIdentification.TaxID = updatedIdentification.AsT0.TaxID;

            var mappedupdatedEntity = updatedEntity.Adapt<EntityForDetailedUpdateDto>();

            mappedupdatedEntity.EntityPrincipalAddress = updatedentityPrincipleAddress.Adapt(mappedupdatedEntity.EntityPrincipalAddress);

            mappedupdatedEntity.RegisteredAgentAddress = updatedregisteredAgentAddress.Adapt(mappedupdatedEntity.RegisteredAgentAddress);

            var entityUserRecords = await _entityUserUnitOfWork
                .ReadRecordsByExpressionAsync(eu => eu.EntityId == (Guid)identificationRecord.EntityId);
            foreach (var entityUserRecord in entityUserRecords)
            {
                await _entityUserPreferencesUnitOfWork.ChangeUserPreferences(new UserPreferenceForCreateOrUpdateDto
                {
                    EntityUserId = entityUserRecord.Id,
                    Key = nameof(UserPreferencesForReadDto.IsBannerRead),
                    Value = Convert.ToInt32(false).ToString()
                });
            }
            return new DueDiligenceDataForUpdateDto
            {
                Identification = adaptedIdentification,
                NPIs = createdDueDiligence.AsT0.NPIs.Adapt<List<NPIsForUpdateDto>>(),
                AssignTaxonomies = createdDueDiligence.AsT0.AssignTaxonomies.Adapt<List<AssignTaxonomiesForUpdateDto>>(),
                EntityData = mappedupdatedEntity
            };
        }

        private async Task<OneOf<DueDiligenceDataForUpdateDto, Response>> EditIndividualPractice(Identifications identificationRecord, Addresses
            addressRecord, DueDiligenceDataForUpdateDto dto)
        {
            var updatedIdentification = await UpdateIdentificationDataByIdentifierId(identificationRecord.Id, dto.Identification);

            addressRecord.LineOne = dto.HomePrimaryAddress.LineOne;
            addressRecord.LineTwo = dto.HomePrimaryAddress.LineTwo;
            addressRecord.State = dto.HomePrimaryAddress.State;
            addressRecord.City = dto.HomePrimaryAddress.City;
            addressRecord.ZipCode = dto.HomePrimaryAddress.ZipCode;

            var updatedAddress = await _addressesUnitOfWork.UpdateAsync(addressRecord);
            await DeleteDueDiligenceRecordsByIdentifierId(identificationRecord.Id);

            var entityrecord = await _genericService.GetRecordExist(_entityUnitOfWork, a => a.Id == (Guid)identificationRecord.EntityId);
            if (entityrecord.IsT1)
                return entityrecord.AsT1;

            if (dto?.EntityData?.EntityImageFile?.FileDetails is not null)
            {
                var checkImageResult = await _genericService.CheckImagesExtensions(dto?.EntityData?.EntityImageFile?.FileDetails);
                if (checkImageResult is not null)
                    return checkImageResult;
                var entityImageFile = await _fileService.UploadFileAsync(dto.EntityData.EntityImageFile, true);
                if (entityImageFile.IsT1)
                    return entityImageFile.AsT1;
                entityrecord.AsT0.EntityImage = entityImageFile.AsT0.Id;
            }
            if (dto?.EntityData?.EntityImageFile?.FileDetails is null && dto?.EntityData?.EntityImageFile?.FileType == 0 && entityrecord.AsT0.EntityImage is not null)
            {
                await _fileService.DeleteFileById((Guid)entityrecord.AsT0.EntityImage);
                entityrecord.AsT0.EntityImage = null;
            }
            
            var updated = await _entityUnitOfWork.UpdateAsync(entityrecord.AsT0);

            var mappedDueDiligenceData = new AssignDueDiligenceForCreateDto();
            mappedDueDiligenceData.AssignTaxonomies = dto.AssignTaxonomies.Adapt<List<AssignTaxonomiesForCreateDto>>();
            mappedDueDiligenceData.NPIs = dto.NPIs.Adapt<List<NPIsForCreateDto>>();
            mappedDueDiligenceData.MedicalLicenses = dto.MedicalLicenses.Adapt<List<MedicalLicenseForCreateDto>>();
            mappedDueDiligenceData.IdentifierId = identificationRecord.Id;
            var createdDueDiligence = await AssignDueDiligenceAsync(mappedDueDiligenceData, false);
            if (createdDueDiligence.IsT1)
                return createdDueDiligence.AsT1;

            var adaptedIdentification = new IdentificationFlowForUpdateDto();
            adaptedIdentification.BaseId = updatedIdentification.AsT0.BaseId;
            adaptedIdentification.TaxID = updatedIdentification.AsT0.TaxID;
            //adaptedIdentification.SelfieImageId = updatedIdentification.AsT0.SelfieImageId;
            //adaptedIdentification.IdentityImageId = updatedIdentification.AsT0.IdentityImageId;
            if (identificationRecord.EntityId is not null)
            {
                var entityUsersRec = await _entityUserUnitOfWork
                        .ReadRecordsByExpressionAsync(eu => eu.EntityId == identificationRecord.EntityId);
                foreach (var entityUserRec in entityUsersRec)
                {
                    await _entityUserPreferencesUnitOfWork.ChangeUserPreferences(new UserPreferenceForCreateOrUpdateDto
                    {
                        EntityUserId = entityUserRec.Id,
                        Key = nameof(UserPreferencesForReadDto.IsBannerRead),
                        Value = Convert.ToInt32(false).ToString()
                    });
                }
            }
            var entityUserRecords = await _entityUserUnitOfWork
                .ReadRecordsByExpressionAsync(eu => eu.ApplicationUserId == identificationRecord.ApplicationUserId);
            foreach (var entityUserRecord in entityUserRecords)
                entityUserRecord.IsProvider = false;
            await _entityUserUnitOfWork.UpdateRangeAsync(entityUserRecords);
            return new DueDiligenceDataForUpdateDto
            {
                Identification = adaptedIdentification,
                HomePrimaryAddress = updatedAddress.Adapt<AddressesForUpdateDto>(),
                NPIs = createdDueDiligence.AsT0.NPIs.Adapt<List<NPIsForUpdateDto>>(),
                MedicalLicenses = createdDueDiligence.AsT0.MedicalLicenses.Adapt<List<MedicalLicenseForUpdateDto>>(),
                AssignTaxonomies = createdDueDiligence.AsT0.AssignTaxonomies.Adapt<List<AssignTaxonomiesForUpdateDto>>(),
            };
        }

        private async Task<OneOf<IdentificationFlowForUpdateDto, Response>> UpdateIdentificationDataByIdentifierId(Guid identifierId, IdentificationFlowForUpdateDto dto)
        {
            var result = await _genericService.GetRecordExist(_identificationUnitOfWork, i => i.Id == identifierId);
            if (result.IsT1)
                return result.AsT1;
            var identificationRecord = result.AsT0;

            if (identificationRecord.ModelType == EntityType.Individual)
            {
                if (dto?.SelfieImageFile?.FileDetails is not null)
                {
                    var checkImageResult = await _genericService.CheckImagesExtensions(dto?.SelfieImageFile?.FileDetails);
                    if (checkImageResult is not null)
                        return checkImageResult;
                    var selfieImageFile = await _fileService.UploadFileAsync(dto.SelfieImageFile, false);
                    if (selfieImageFile.IsT1)
                        return selfieImageFile.AsT1;
                    identificationRecord.SelfieImageId = _dataProtector.Protect(selfieImageFile.AsT0.Id.ToString());
                }
                if (dto?.IdentityImageFile?.FileDetails is not null)
                {
                    var identityImageFile = await _fileService.UploadFileAsync(dto.IdentityImageFile, false);
                    if (identityImageFile.IsT1)
                        return identityImageFile.AsT1;
                    identificationRecord.IdentityImageId = _dataProtector.Protect(identityImageFile.AsT0.Id.ToString());
                }
            }
            identificationRecord.TaxID = dto.TaxID;
            var updatedIdentification = await _identificationUnitOfWork.UpdateAsync(identificationRecord);
            return updatedIdentification.Adapt<IdentificationFlowForUpdateDto>();
        }

        private async Task DeleteDueDiligenceRecordsByIdentifierId(Guid identifierId)
        {
            await _NPIsUnitOfWork.DeleteRecordByExpression(a => a.IdentifierId == identifierId);
            await _medicalLicenseUnitOfWork.DeleteRecordByExpression(a => a.IdentifierId == identifierId);
            await _assignTaxonomiesUnitOfWork.DeleteRecordByExpression(a => a.IdentifierId == identifierId);
        }

        private async Task<OneOf<Entity, Response>> CreateEntityAsync(IdentificationFlowForCreateDto dto)
        {
            var entity = dto.Entity.Adapt<Entity>();
            if (dto?.Entity?.EntityImageFile?.FileDetails is not null)
            {
                var checkImageResult = await _genericService.CheckImagesExtensions(dto?.Entity?.EntityImageFile?.FileDetails);
                if (checkImageResult is not null)
                    return checkImageResult;
                var entityImageFileResult = await _fileService
                    .UploadFileAsync(dto.Entity.EntityImageFile, true);
                if (entityImageFileResult.IsT1)
                    return entityImageFileResult.AsT1;
                entity.EntityImage = entityImageFileResult.AsT0.Id;
            }
            else
                entity.EntityImage = null;
            var entityPrincipalAddress = dto.EntityPrincipalAddress.Adapt<Addresses>();
            var entityPrincipalAddressId = (await _addressesUnitOfWork.CreateAsync(entityPrincipalAddress)).Id;
            entity.EntityPrincipalAddressId = entityPrincipalAddressId;
            if (entity.EntityType == EntityType.Group)
            {
                var registeredAgentAddress = dto.RegisteredAgentAddress.Adapt<Addresses>();
                var registeredAgentAddressId = (await _addressesUnitOfWork.CreateAsync(registeredAgentAddress)).Id;
                entity.RegisteredAgentAddressId = registeredAgentAddressId;
            }
            entity.Fees = 20;
            entity.InternalPracticeFees = 8;
            return await _entityUnitOfWork.CreateAsync(entity);
        }

        private async System.Threading.Tasks.Task CreateLocationAsync(Entity entity)
        {
            var location = new Locations();
            location.AddressId = entity.EntityPrincipalAddressId;
            location.EntityId = entity.Id;
            if (entity.EntityType == EntityType.Individual) location.Name = "Home Address";
            if (entity.EntityType == EntityType.Group) location.Name = "Entity Principal Address";
            await _locationUnitOfWork.CreateAsync(location);
        }

        private async Task<EntityUserForReadDto> CreateEntityUserAsync(IdentificationFlowForCreateDto dto, Entity createdEntity)
        {
            var entityUser = new EntityUsers
            {
                EntityId = createdEntity.Id,
                ApplicationUserId = dto.ApplicationUserId,
                IsOwner = true,
                IsApproved = true,
                IsCertified = true,
                IsEnabled = true,
                LastCertifiedDate = DateTime.UtcNow,
                IsProvider = await _entityUserService.IsProvider(dto.ApplicationUserId)
            };
            await _entityUserUnitOfWork.CreateAsync(entityUser);
            return entityUser.Adapt<EntityUserForReadDto>();
        }

        private async Task<OneOf<Identifications, Response>> CreateIdentificationAsync(IdentificationFlowForCreateDto dto, Entity createdEntity)
        {
            var identification = dto.Identification.Adapt<Identifications>();
            if (dto?.Entity?.EntityType == EntityType.Individual)
            {
                identification.ModelType = EntityType.Individual;
                identification.ModelId = dto.ApplicationUserId;
                if (dto?.Identification?.IdentityImageFile?.FileDetails is not null)
                {
                    var identityImageFileResult = await _fileService
                    .UploadFileAsync(dto.Identification.IdentityImageFile, false);
                    if (identityImageFileResult.IsT1)
                        return identityImageFileResult.AsT1;
                    identification.IdentityImageId = _dataProtector.Protect(identityImageFileResult.AsT0.Id.ToString());
                }
                if (dto?.Identification?.SelfieImageFile?.FileDetails is not null)
                {
                    var selfieImageFileResult = await _fileService
                    .UploadFileAsync(dto.Identification.SelfieImageFile, false);
                    if (selfieImageFileResult.IsT1)
                        return selfieImageFileResult.AsT1;
                    identification.SelfieImageId = _dataProtector.Protect(selfieImageFileResult.AsT0.Id.ToString());
                }

                await MarkCaptureIdentitySessionsAsExpiredAsync(identification.ApplicationUserId, null);
            }
            if (dto?.Entity?.EntityType == EntityType.Group)
            {
                identification = new Identifications
                {
                    ModelType = EntityType.Group,
                    ModelId = createdEntity.Id.ToString(),
                    IdentityImageId = null,
                    SelfieImageId = null
                };
            }

            identification.ApplicationUserId = dto.ApplicationUserId;
            identification.EntityId = createdEntity.Id;

            return await _identificationUnitOfWork.CreateAsync(identification);
        }

        private async Task<Response> CreateDueDiligenceRecordAsync(Guid IdentifierId, bool isNew)
        {
            var identificationResult = await _genericService.GetRecordExist(_identificationUnitOfWork, i => i.Id == IdentifierId);
            if (identificationResult.IsT1)
                return identificationResult.AsT1;
            var identificationRecord = identificationResult.AsT0;
            var dueDiligenceRecord = new DueDiligenceVerificationQueues();

            await _dueDiligenceUnitOfWork.DeleteRecordByExpression(a => a.IdentificationId == IdentifierId);

            dueDiligenceRecord.IdentificationId = IdentifierId;
            if (identificationRecord.ModelType == EntityType.Group)
                dueDiligenceRecord.EntityType = EntityType.Group;
            else
                dueDiligenceRecord.EntityType = EntityType.Individual;
            dueDiligenceRecord.IsReDueDiligence = isNew == true ? false : true;
            await _dueDiligenceUnitOfWork.CreateAsync(dueDiligenceRecord);

            var entity = await _genericService.GetRecordExistTracked(_entityUnitOfWork, i => i.Id == identificationRecord.EntityId);
            if (entity.IsT1)
                return entity.AsT1;
            var entityRecord = entity.AsT0;
            entityRecord.IsApproved = false;
            var updatedEntity = await _entityUnitOfWork.UpdateAsync(entityRecord);

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.WentToVerificationQueueSuccessfully);
        }

        private async Task<Response> CheckExistingRecordsForStateId(List<Guid> ids)
        {
            foreach (var id in ids)
            {
                var state = await _genericService.CheckRecordExist(_statesUnitOfWork, e => e.Id == id, null, false);
                return state;
            }
            return null;
        }

        private async Task<Response> CheckExistingRecordsForTaxonomyId(List<int> ids)
        {
            foreach (var id in ids)
            {
                var taxonomy = await _taxonomiesUnitOfWork.GetTaxonomyByIdAsync(id);
                if (taxonomy is null)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Taxonomy));
            }
            return null;
        }

        private async Task<OneOf<AssignDueDiligenceForReadDto, Response>> AssignDueDiligenceForIndividual(
            Guid identifierId,
            List<NPIsForCreateDto> npis,
            List<MedicalLicenseForCreateDto> medicalLicenses,
            List<AssignTaxonomiesForCreateDto> assignTaxonomies,
            bool isNew)
        {
            // ---------------------------------------------
            // Step 1: Validate existence of the identification record
            var result = await _genericService.GetRecordExist(_identificationUnitOfWork, i => i.Id == identifierId);
            if (result.IsT1)
                return result.AsT1;

            var identification = result.AsT0;

            // ---------------------------------------------
            // Step 2: Validate that exactly one taxonomy is marked as primary
            var hasOneIsPrimary = HasOnePrimaryTaxonomy(assignTaxonomies);
            if (!hasOneIsPrimary)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.OnlyOnePrimaryTaxonomy);

            // ---------------------------------------------
            // Step 3: Initialize collections for bulk creation
            var toBeCreatedNpisList = new List<NPIs>();
            var toBecreatedMedicalLicensesList = new List<MedicalLicenses>();
            var toBecreatedAssignedTaxonomiesList = new List<AssignTaxonomies>();

            // ---------------------------------------------
            // Step 4: Process AssignTaxonomies - map, validate duplicates, prepare for insert
            foreach (var assignTaxonomy in assignTaxonomies)
            {
                var mappedAssignTaxonomy = assignTaxonomy.Adapt<AssignTaxonomies>();
                mappedAssignTaxonomy.IdentifierId = identifierId;

                var existingRecordsForTaxonomyIdAndIdentifierId =
                    await CheckExistingRecordsForTaxonomyIdAndIdentifierId(mappedAssignTaxonomy.TaxonomyId, identifierId);

                if (existingRecordsForTaxonomyIdAndIdentifierId is not null)
                    return existingRecordsForTaxonomyIdAndIdentifierId;

                toBecreatedAssignedTaxonomiesList.Add(mappedAssignTaxonomy);
            }

            // Convert mapped list for read projection (unused here, but kept consistent)
            toBecreatedAssignedTaxonomiesList.Adapt<List<AssignTaxonomiesForReadDto>>();

            // ---------------------------------------------
            // Step 5: Process NPIs - map, validate duplicates, prepare for insert
            foreach (var npi in npis)
            {
                var mappedNpi = npi.Adapt<NPIs>();
                mappedNpi.IdentifierId = identifierId;

                var existingRecordsForNPINumber =
                    await CheckExistingRecordsForNPINumber(mappedNpi.NpiNumber, identification.TaxID, identifierId, isNew);

                if (existingRecordsForNPINumber is not null)
                    return existingRecordsForNPINumber;

                toBeCreatedNpisList.Add(mappedNpi);
            }

            // Convert mapped list for read projection
            toBeCreatedNpisList.Adapt<List<NPIsForReadDto>>();

            // ---------------------------------------------
            // Step 6: Process Medical Licenses - map, validate duplicates, prepare for insert
            foreach (var medicalLicense in medicalLicenses)
            {
                var mappedMedicalLicense = medicalLicense.Adapt<MedicalLicenses>();
                mappedMedicalLicense.IdentifierId = identifierId;

                var existingRecordsForLicenceNumberAndStateId =
                    await CheckExistingRecordsForLicenseNumber(mappedMedicalLicense.LicenseNumber, identifierId);

                if (existingRecordsForLicenceNumberAndStateId is not null)
                    return existingRecordsForLicenceNumberAndStateId;

                toBecreatedMedicalLicensesList.Add(mappedMedicalLicense);
            }

            // Convert mapped list for read projection
            toBecreatedMedicalLicensesList.Adapt<List<MedicalLicenseForReadDto>>();

            // ---------------------------------------------
            // Step 7: Bulk create AssignTaxonomies, NPIs, and Medical Licenses
            var createdAssignTaxonomy = await _assignTaxonomiesUnitOfWork.AddRangeAsync(toBecreatedAssignedTaxonomiesList);
            var createdNpi = await _NPIsUnitOfWork.AddRangeAsync(toBeCreatedNpisList);
            var createdMedicalLicense = await _medicalLicenseUnitOfWork.AddRangeAsync(toBecreatedMedicalLicensesList);

            // ---------------------------------------------
            // Step 8: Retrieve practice name or fallback to user name
            var practiceName = await _identificationUnitOfWork.GetSelectedColumnsByCondition(
                i => i.Id == identifierId, i => i.Entity.Name);

            if (practiceName is null || practiceName == string.Empty)
            {
                var user = await _identificationUnitOfWork.GetSelectedColumnsByCondition(
                    i => i.Id == identifierId, i => i.ApplicationUser);

                var userNameFormat = new NamingFormatter()
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    NamingFormatterType = "FL"
                };

                practiceName = userNameFormat.ToString();
            }

            // ---------------------------------------------
            // Step 9: Handle Due Diligence record creation and notifications
            var dueDiligence = await _dueDiligenceUnitOfWork.ReadRecordByExpressionAsync(d => d.IdentificationId == identifierId);

            if (dueDiligence is not null)
            {
                // Existing record: create new Due Diligence if needed
                await CreateDueDiligenceRecordAsync(identifierId, isNew);

                // If the record was previously approved or denied, trigger a system admin email
                if ((dueDiligence.Status == Status.Denied || dueDiligence.Status == Status.Approved))
                    await SendNewSetupRequestEmailToSystemAdmins(practiceName, false);
            }
            else if (dueDiligence is null && (identification.IdentityImageId != null && identification.SelfieImageId != null))
            {
                // No existing record and both images are available ? create new record and send email
                await CreateDueDiligenceRecordAsync(identifierId, isNew);
                await SendNewSetupRequestEmailToSystemAdmins(practiceName, isNew);
            }

            // ---------------------------------------------
            // Step 10: Track user journey for assigned due diligence
            var userJourneyRecord = new UserJourney
            {
                ActionStatus = SetupStatus.AssignedDueDiligence,
                UserId = identification.ApplicationUserId,
                EntityId = identification.EntityId
            };

            await _userJourneyUnitOfWork.CreateAsync(userJourneyRecord);

            // ---------------------------------------------
            // Step 11: Return successful response with created records
            return new AssignDueDiligenceForReadDto
            {
                NPIs = createdNpi.Adapt<List<NPIsForReadDto>>(),
                AssignTaxonomies = createdAssignTaxonomy.Adapt<List<AssignTaxonomiesForReadDto>>(),
                MedicalLicenses = createdMedicalLicense.Adapt<List<MedicalLicenseForReadDto>>()
            };
        }

        private async Task<OneOf<AssignDueDiligenceForReadDto, Response>> AssignDueDiligenceForEntity(Guid identifierId, List<NPIsForCreateDto> npis, string taxId, List<AssignTaxonomiesForCreateDto> assignTaxonomies, bool isNew)
        {
            var result = await _genericService.GetRecordExist(_identificationUnitOfWork, i => i.Id == identifierId);
            if (result.IsT1)
                return result.AsT1;
            var identification = result.AsT0;
            var hasOneIsPrimary = HasOnePrimaryTaxonomy(assignTaxonomies);
            if (!hasOneIsPrimary)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.OnlyOnePrimaryTaxonomy);

            var toBeCreatedNpisList = new List<NPIs>();
            var toBeCreatedAssignedTaxonomiesList = new List<AssignTaxonomies>();

            foreach (var assignTaxonomy in assignTaxonomies)
            {
                var mappedAssignTaxonomy = assignTaxonomy.Adapt<AssignTaxonomies>();
                mappedAssignTaxonomy.IdentifierId = identifierId;
                var existingRecordsForTaxonomyIdAndIdentifierId = await CheckExistingRecordsForTaxonomyIdAndIdentifierId(mappedAssignTaxonomy.TaxonomyId, identifierId);
                if (existingRecordsForTaxonomyIdAndIdentifierId is not null)
                    return existingRecordsForTaxonomyIdAndIdentifierId;
                toBeCreatedAssignedTaxonomiesList.Add(mappedAssignTaxonomy);
            }
            toBeCreatedAssignedTaxonomiesList.Adapt<List<AssignTaxonomiesForReadDto>>();
            if (npis is null)
            {
                var existingRecordsForNPINumber = await CheckExistingRecordsForNPINumber(null, taxId, identifierId, isNew);
                if (existingRecordsForNPINumber is not null)
                    return existingRecordsForNPINumber;
            }
            else
            {
                foreach (var npi in npis)
                {
                    var mappedNpi = npi.Adapt<NPIs>();
                    mappedNpi.IdentifierId = identifierId;
                    var existingRecordsForNPINumber = await CheckExistingRecordsForNPINumber(mappedNpi.NpiNumber, taxId, identifierId, isNew);
                    if (existingRecordsForNPINumber is not null)
                        return existingRecordsForNPINumber;
                    toBeCreatedNpisList.Add(mappedNpi);
                }
                toBeCreatedNpisList.Adapt<List<NPIsForReadDto>>();
                var createdNpi = await _NPIsUnitOfWork.AddRangeAsync(toBeCreatedNpisList);
            }
            var createdAssignTaxonomy = await _assignTaxonomiesUnitOfWork.AddRangeAsync(toBeCreatedAssignedTaxonomiesList);

            var userJourneyRecord = new UserJourney();
            userJourneyRecord.ActionStatus = SetupStatus.AssignedDueDiligence;
            userJourneyRecord.UserId = identification.ApplicationUserId;
            userJourneyRecord.EntityId = identification.EntityId;
            userJourneyRecord.CreatedAt = DateTime.UtcNow;
            await _userJourneyUnitOfWork.CreateAsync(userJourneyRecord);
            var practiceName = await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identifierId, i => i.Entity.Name);
            identification.TaxID = taxId;
            await _identificationUnitOfWork.UpdateAsync(identification);
            var dueDiligence = await _dueDiligenceUnitOfWork.ReadRecordByExpressionAsync(d => d.IdentificationId == identifierId);
            if (dueDiligence is not null)
            {
                await CreateDueDiligenceRecordAsync(identifierId, isNew);
                if ((dueDiligence.Status == Status.Denied || dueDiligence.Status == Status.Approved))
                    await SendNewSetupRequestEmailToSystemAdmins(practiceName, false);
            }
            else
            {
                await CreateDueDiligenceRecordAsync(identifierId, isNew);
                await SendNewSetupRequestEmailToSystemAdmins(practiceName, true);
            }
            return new AssignDueDiligenceForReadDto
            { AssignTaxonomies = createdAssignTaxonomy.Adapt<List<AssignTaxonomiesForReadDto>>() };
        }

        private async Task SendNewSetupRequestEmailToSystemAdmins(string practiceName, bool isNew)
        {
            var legalInfo = await _genericService.GetGlobalInfo();
            string MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

            var systemAdmins = await _userManager.Users
                .Where(u => u.IsAdmin)
                .Select(u => new
                {
                    u.Email,
                    UserName = new NamingFormatter()
                    {
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        NamingFormatterType = "FL"
                    },
                    u.Id,
                })
                .ToListAsync();
            foreach (var systemAdmin in systemAdmins)
            {
                string emailBody;
                string emailSubject;
                string nameOf;
                if (isNew)
                {
                    emailBody = ResponseMessages.TheNewPracticeSetupRequiresAnAction;
                    emailSubject = ResponseMessages.NewPracticeSetupRequest;
                    nameOf = nameof(ResponseMessages.TheNewPracticeSetupRequiresAnAction);
                }
                else
                {
                    emailBody = ResponseMessages.TheModifiedPracticeRecordsRequiresAnAction;
                    emailSubject = ResponseMessages.ModifiedPracticeRecords;
                    nameOf = nameof(ResponseMessages.TheModifiedPracticeRecordsRequiresAnAction);
                }
                var formattedEmailBody = string.Format(emailBody, systemAdmin.UserName, practiceName, Routes.SystemAdminLoginPage(_webHostEnvironment), MedExchangeCorporateAddress);

                var message = new EmailSender(new string[] { systemAdmin.Email! }, emailSubject, formattedEmailBody, nameOf);
                var emailResult = await _emailService.SendEmail(message, ToType.SystemAdmin);
            }
        }

        private bool HasOnePrimaryTaxonomy(List<AssignTaxonomiesForCreateDto> taxonomies)
        {
            return taxonomies.Count(t => t.IsPrimary) == 1;
        }

        private async Task<Response> CheckExistingRecordsForTaxonomyIdAndIdentifierId(int taxonomyId, Guid identifierId)
        {
            var result = await _genericService.CheckRecordExist(_assignTaxonomiesUnitOfWork,
                t => t.IdentifierId == identifierId && t.TaxonomyId == taxonomyId,
                              ResponseMessages.TaxonomyIsAlreadyAssignedToThisEntity, true);
            return result;
        }

        private async Task<Response> CheckExistingRecordsForLicenseNumber(string licenseNumber, Guid identifierId)
        {
            var licenseNumberResponse = string.Format(ResponseMessages.ThisMedicalLicenseRecordIsAlreadyExisted, licenseNumber);
            var result = await _genericService.CheckRecordExist(_medicalLicenseUnitOfWork,
                t => t.LicenseNumber == licenseNumber && t.IdentifierId != identifierId,
                              licenseNumberResponse, true);
            return result;
        }

        private async Task<Response> CheckExistingRecordsForNPINumber(string NPINumber, string taxId, Guid identifierId, bool isNew)
        {
            //extract all special characters from the taxId
            taxId = Regex.Replace(taxId, "[^0-9]", "");
            var entityType = await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identifierId, i => i.ModelType);
            if (entityType == EntityType.Group)
            {
                //check if there is another record with the same taxId but the entity type is not group
                var existingTaxIdWithDifferentEntityType = await _identificationUnitOfWork.ReadRecordByExpressionAsync(
                                       i => i.TaxID == taxId && i.ModelType != EntityType.Group && (isNew || i.Id != identifierId));
                if (existingTaxIdWithDifferentEntityType != null)
                    return await _genericService.CreateResponse(ResponseMessages.Error,
                                               "The Tax-ID number you've entered is already belongs to another Practice");

                var existingTaxIdWithNullNpi = await _identificationUnitOfWork.ReadRecordByExpressionAsync(
                    i => i.TaxID == taxId && i.Npis == null && (isNew || i.Id != identifierId));

                if (existingTaxIdWithNullNpi != null)
                    return await _genericService.CreateResponse(ResponseMessages.Error,
                        "This TAX ID already exists without an NPI. No new records can be added with this TAX ID.");
                if (string.IsNullOrEmpty(NPINumber))
                {
                    var existingTaxId = await _identificationUnitOfWork.ReadRecordByExpressionAsync(i => i.TaxID == taxId && (isNew || i.Id != identifierId));
                    if (existingTaxId != null)
                        return await _genericService.CreateResponse(ResponseMessages.Error,
                            "This TAX ID already exists. You cannot add a record without NPI for this TAX ID.");
                }
                else
                {
                    var existingCombination = await _identificationUnitOfWork.ReadRecordByExpressionAsync(
                        i => i.TaxID == taxId && i.Npis.Any(n => n.NpiNumber == NPINumber) && (isNew || i.Id != identifierId));

                    if (existingCombination != null)
                        return await _genericService.CreateResponse(ResponseMessages.Error,
                            $"The combination of TAX ID {taxId} and NPI {NPINumber} already exists.");
                }
            }
            else
            {
                var npiResponse = string.Format(ResponseMessages.ThisNpiRecordIsAlreadyExisted, NPINumber);
                return isNew ? await _genericService.CheckRecordExist(_NPIsUnitOfWork,
                    t => t.NpiNumber == NPINumber, npiResponse, true)
                    : await _genericService.CheckRecordExist(_NPIsUnitOfWork,
                    t => t.NpiNumber == NPINumber && t.IdentifierId != identifierId, npiResponse, true);
            }
            return null;
        }

        private async Task<OneOf<bool, Response>> HasDuplicateLicenseNumbers(List<MedicalLicenseForCreateDto> medicalLicenses)
        {
            var uniqueLicenseNumbers = new HashSet<string>();

            foreach (var medicalLicense in medicalLicenses)
            {
                var licenseNumber = medicalLicense.LicenseNumber;

                if (uniqueLicenseNumbers.Contains(licenseNumber))
                {
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.CannotInsertDuplicateLicenseNumbers);
                }
                else
                {
                    uniqueLicenseNumbers.Add(licenseNumber);
                }
            }

            return true;
        }

        private async Task<OneOf<bool, Response>> HasDuplicateNPINumbers(List<NPIsForCreateDto> NPIs)
        {
            var uniqueNPINumbers = new HashSet<string>();

            foreach (var npi in NPIs)
            {
                var npiNumber = npi.NpiNumber;

                if (uniqueNPINumbers.Contains(npiNumber))
                {
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.CannotInsertDuplicateNpiNumbers);
                }
                else
                {
                    uniqueNPINumbers.Add(npiNumber);
                }
            }

            return true;
        }

        private async Task<AddressesForReadDto> MapAddress(Addresses address)
        {
            var mappedAddress = new AddressesForReadDto();
            mappedAddress.LineOne = address.LineOne;
            mappedAddress.LineTwo = address.LineTwo;
            mappedAddress.City = address.City;
            mappedAddress.State = address.State;
            mappedAddress.ZipCode = address.ZipCode;

            return mappedAddress;
        }

        private async Task<Response> CheckExistingRecordsForTaxId(string taxId, Guid identifierId)
        {
            var result = await _genericService.CheckRecordExist(_identificationUnitOfWork,
                t => t.TaxID == taxId && t.Id != identifierId,
                              ResponseMessages.ThisTaxIdRecordIsAlreadyExisted, true);
            return result;
        }

        public async Task<OneOf<string, Response>> CreateIndividualPracticeForExistingProvider(string userId, TechnicalSupportCreateDto technicalSupportCreateDto)
        {
            var identification = await _identificationUnitOfWork
                .ReadRecordByExpressionAsync(i => i.ModelId == userId && i.ModelType == EntityType.Individual);
            if (identification.EntityId is not null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserOwnsAnIndividualPractice);
            var dueDiligenceStatus = await _dueDiligenceUnitOfWork.GetSelectedColumnsByCondition(d => d.IdentificationId == identification.Id, d => d.Status);
            var userName = await _userService.GetUserName(userId);
            var location = await _locationUnitOfWork
                .ReadRecordByExpressionAsync(l => l.ProviderId == userId && l.Name == "Home Address");
            var entity = new Entity
            {
                Name = userName,
                DoingBusinessAsName = userName,
                EntityType = EntityType.Individual,
                EntityPrincipalAddressId = location.AddressId,
                IsApproved = dueDiligenceStatus == Status.Pending || dueDiligenceStatus == Status.Denied ? false : true,
                EntityImage = Guid.Empty,
                Fees = 20,
                TechnicalSupportEmail = technicalSupportCreateDto.TechnicalSupportEmail,
                TechnicalSupportName = technicalSupportCreateDto.TechnicalSupportName,
                TechnicalSupportPhoneNumber = technicalSupportCreateDto.TechnicalSupportPhoneNumber
            };
            entity = await _entityUnitOfWork.CreateAsync(entity);
            var userJourneyRecord = new Common.Entities.UserJourney();
            userJourneyRecord.ActionStatus = SetupStatus.AssignedDueDiligence;
            userJourneyRecord.UserId = userId;
            userJourneyRecord.EntityId = entity.Id;
            await _userJourneyUnitOfWork.CreateAsync(userJourneyRecord);
            var entityUser = new EntityUsers
            {
                IsOwner = true,
                IsApproved = dueDiligenceStatus == Status.Pending || dueDiligenceStatus == Status.Denied ? false : true,
                EntityId = entity.Id,
                ApplicationUserId = userId,
                IsCertified = true,
                IsEnabled = true,
                LastCertifiedDate = DateTime.UtcNow,
                IsProvider = await _entityUserService.IsProvider(userId)
            };
            var roleAdmin = Enum.GetName(typeof(Roles), 3);
            var roleId = await _roleManager.Roles
                 .Where(r => r.Name == roleAdmin)
                 .Select(r => r.Id)
                 .FirstOrDefaultAsync();
            var entityUserRole = new ApplicationUserRole
            {
                EntityId = entity.Id,
                UserId = userId,
                RoleId = roleId
            };

            var entityCertificate = _encryptionService.GenerateSelfSignedCertificate(entity.Id.ToString());
            identification.EntityId = entity.Id;
            location.EntityId = entity.Id;
            await _dbContext.AddAsync(entityUserRole);
            await _dbContext.SaveChangesAsync();
            await _identificationUnitOfWork.UpdateAsync(identification);
            await _locationUnitOfWork.UpdateAsync(location);
            await _entityUserUnitOfWork.CreateAsync(entityUser);
            return entity.Id.ToString();
        }

        public async Task<Response> SendCompleteProviderIdentityLink(SendIdentityDocumentsLinkDto dto)
        {
            var globalInfo = await _genericService.GetGlobalInfo();
            var MedExchangeCorporateAddress = globalInfo.MedExchangeCorporateAddress.ToString();

            var identification =
                await _identificationUnitOfWork
                .ReadRecordByExpressionAsync(i => i.Id == dto.IdentifierId && i.ApplicationUserId == dto.UserId
                 && i.ApplicationUser.Email == dto.UserEmail && i.ModelType == EntityType.Individual);

            if (identification is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Identifier));
            if (identification.IdentityImageId != null && identification.SelfieImageId != null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.IdentificationCompleted);

            var entityIdFromToken = _currentUser.GetEntityId();
            var checkAuthrizeEntity = await _entityUserUnitOfWork
                .IsRecordExistByExpressionAsync(eu => eu.ApplicationUserId == identification.ApplicationUserId && eu.EntityId == Guid.Parse(entityIdFromToken) && eu.IsCertified);
            if (!checkAuthrizeEntity)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            var linksSentBefore = await _linksUnitOfWork
                .ReadRecordsByExpressionAsync(l => l.TokenOrLink == dto.IdentifierId.ToString());
            if (linksSentBefore is not null && linksSentBefore.Count > 0)
            {
                foreach (var linkSentBefore in linksSentBefore)
                    linkSentBefore.IsDeleted = true;
                await _linksUnitOfWork.UpdateRangeAsync(linksSentBefore);
            }
            var link = new Links
            {
                TokenOrLink = dto.IdentifierId.ToString(),
                LinkType = LinkType.Email,
            };
            var linkResult = await _linksUnitOfWork.CreateAsync(link);
            var context = _contextAccessor.HttpContext;
            var scheme = context.Request.Scheme + "://" + context.Request.Host;
            var callBackUrl = scheme +
            _urlHelper.Action(Actions.RedirectCompleteProvider, ApiControllers.Identifications, new
            {
                linkId = linkResult.Id,
                userId = dto.UserId,
            });
            var formattedEmailBody = string.Format(ResponseMessages.CompleteProviderEmailBody, callBackUrl, MedExchangeCorporateAddress);
            var message = new EmailSender(new string[] { dto.UserEmail! }, ResponseMessages.CompleteIdentificationLink, formattedEmailBody, nameof(ResponseMessages.CompleteProviderEmailBody));
            var emailResult = await _emailService.SendEmail(message, ToType.Provider);

            var userPhone = await _userManager
                .Users
                .Where(u => u.Id == dto.UserId
                    && u.PhoneNumberConfirmed && u.ReceiveSmsMessages && u.TwilioOptedIn)
                .Select(u => u.PhoneNumber)
                .FirstOrDefaultAsync();
            if (userPhone is not null)
            {
                var formattedSmsBody = string.Format(ResponseMessages.CompleteProviderSms, callBackUrl);
                var smsData = new SmsData { ToPhoneNumber = userPhone };
                var smsResult = await _twilioSmsService.SendSms(smsData, formattedSmsBody, SmsReceiver.User);

                if (!smsResult.IsT0 || smsResult.AsT0.Status != ResponseMessages.Disabled)
                {
                    TransmissionStatus finalStatus;
                    string? sid = null;
                    string? errorMessage = null;

                    if (smsResult.IsT0)
                    {
                        var response = smsResult.AsT0;
                        finalStatus = TransmissionStatus.Failed;
                        errorMessage = response.Message;
                    }
                    else if (smsResult.IsT1)
                    {
                        sid = smsResult.AsT1;
                        finalStatus = TransmissionStatus.Sending;
                    }
                    else
                    {
                        finalStatus = TransmissionStatus.Failed;
                        errorMessage = "Unknown SMS result";
                    }

                    var smsNotificationAuditLogDto = new NotificationAuditLogForCreateDto
                    {
                        FromName = ResponseMessages.System,
                        FromEmailOrPhoneNumber = _twilioSmsService.GetTwilioPhoneNumber(),
                        ToType = ToType.Provider,
                        NotificationsType = NotificationsTypes.SMS,
                        Status = finalStatus,
                        TwilioSmsSid = sid,
                        TransmissionError = errorMessage,
                        MessageTitle = ResponseMessages.CompleteIdentificationLink,
                        MessageContents = formattedSmsBody,
                        ToEmailsOrPhoneNumber = new List<NotificationAuditLogRecipientEmailOrPhoneNumberDto>
                        {
                            new NotificationAuditLogRecipientEmailOrPhoneNumberDto
                            {
                                EmailOrPhoneNumber = userPhone
                            }
                        }
                    };

                    await _notificationAuditLogUnitOfWork.LogNotificationAsync(smsNotificationAuditLogDto);
                }
            }
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.LinkSent);
        }

        private async Task MarkCaptureIdentitySessionsAsExpiredAsync(string userId, FilePropertyName? type)
        {
            var sessionLinks = new List<Links>();
            if (type is null)
                sessionLinks = await _linksUnitOfWork
                .ReadRecordsByExpressionAsync(l => l.TokenOrLink == userId);
            else
                sessionLinks = await _linksUnitOfWork
                    .ReadRecordsByExpressionAsync(l => l.TokenOrLink == userId && l.LinkType == (LinkType)type);

            if (sessionLinks is not null && sessionLinks.Count > 0)
            {
                foreach (var session in sessionLinks)
                    session.IsDeleted = true;

                await _linksUnitOfWork.UpdateRangeAsync(sessionLinks);
            }
        }
    }
}