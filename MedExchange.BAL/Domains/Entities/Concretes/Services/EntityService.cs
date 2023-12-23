namespace MedExchange.BAL.Domains.Entities.Concretes.Services
{
    public class EntityService : IEntityService
    {
        private readonly IEmailService _emailService;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly IOrdersUnitOfWork _ordersUnitOfWork;
        private readonly IServicesUnitOfWork _servicesUnitOfWork;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWork;
        private readonly IInvitationUnitOfWork _invitationUnitOfWork;
        private readonly IValidator<InvitationsDto> _invitationsValidator;
        private readonly ICurrentUser _currentUser;
        private readonly IAddressesUnitOfWork _addressesUnitOfWork;
        private readonly IFileService _fileService;
        private readonly IDueDiligenceUnitOfWork _dueDiligenceUnitOfWork;
        private readonly ISieveProcessor _sieveProcessor;
        private readonly IGenericService _genericService;
        private readonly IInvitationService _invitationService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDataProtectorService _dataProtectionService;
        private readonly IBaseUnitOfWork<Identifications> _identificationsUnitOfWork;
        private readonly IBaseUnitOfWork<EntityNotes> _entityNotesUnitOfWork;
        private readonly IEntityFavouritePracticesUnitOfWork _entityFavouritePracticesUnitOfWork;
        private readonly ILocationsUnitOfWork _locationsUnitOfWork;
        private readonly ILocationService _locationService;
        private readonly IEntitySavedServicesService _entitySavedServicesService;
        private readonly IEntityUserService _entityUserService;
        private readonly ApplicationDbContext _dbContext;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuthService _authService;
        private readonly IStripeTransactionsService _stripeTransactionsService;
        private readonly IHubContext<NotificationHub, INotificationHubClient> _notify;
        private readonly IUserService _userService;
        private readonly IBankAccountInfosUnitOfWork _bankAccountInfosUnitOfWork;
        private readonly IBillableItemsUnitOfWork _billableItemsUnitOfWork;
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1);
        private readonly IBaseUnitOfWork<RefreshToken> _refreshTokenUnitOfWork;
        private readonly IServiceProvider _serviceProvider;
        private readonly IEntityUserNotificationsService _entityUserNotificationsService;
        private readonly IEntityUserNotificationsUnitOfWork _entityUserNotificationsUnitOfWork;
        private readonly IEntitySettingsUnitOfWork _entitySettingsUnitOfWork;
        private readonly IEntityUserPreferencesUnitOfWork _entityUserPreferencesUnitOfWork;

        public EntityService(IEmailService emailService,
            IEntityUnitOfWork entityUnitOfWork,
            IInvitationUnitOfWork invitationUnitOfWork,
            IEntityUserUnitOfWorks entityUserUnitOfWork,
            IValidator<InvitationsDto> invitationsValidator,
            ICurrentUser currentUser,
            IAddressesUnitOfWork addressesUnitOfWork,
            IFileService fileService,
            IGenericService genericService,
            IDueDiligenceUnitOfWork dueDiligenceUnitOfWork,
            ISieveProcessor sieveProcessor,
            IInvitationService invitationService,
            IWebHostEnvironment webHostEnvironment,
            IDataProtectorService dataProtectionService,
            IOrdersUnitOfWork ordersUnitOfWork,
            IServicesUnitOfWork servicesUnitOfWork,
            IEntityFavouritePracticesUnitOfWork entityFavouritePracticesUnitOfWork,
            ILocationsUnitOfWork locationsUnitOfWork,
            ILocationService locationService,
            IEntitySavedServicesService entitySavedServicesService,
            IEntityUserService entityUserService,
            ApplicationDbContext dbContext,
            IAuthService authService,
            RoleManager<ApplicationRole> roleManager,
            IBaseUnitOfWork<Identifications> identificationsUnitOfWork,
            UserManager<ApplicationUser> userManager,
            IStripeTransactionsService stripeTransactionsService,
            IHubContext<NotificationHub, INotificationHubClient> notify,
            IUserService userService,
            IBaseUnitOfWork<EntityNotes> entityNotesUnitOfWork,
            IBankAccountInfosUnitOfWork bankAccountInfosUnitOfWork,
            IBillableItemsUnitOfWork billableItemsUnitOfWork,
            IBaseUnitOfWork<RefreshToken> refreshTokenUnitOfWork,
            IServiceProvider serviceProvider,
            IEntityUserNotificationsService entityUserNotificationsService,
            IEntityUserNotificationsUnitOfWork entityUserNotificationsUnitOfWork, 
            IEntitySettingsUnitOfWork entitySettingsUnitOfWork,
            IEntityUserPreferencesUnitOfWork entityUserPreferencesUnitOfWork)
        {
            _emailService = emailService;
            _entityUnitOfWork = entityUnitOfWork;
            _invitationUnitOfWork = invitationUnitOfWork;
            _entityUserUnitOfWork = entityUserUnitOfWork;
            _invitationsValidator = invitationsValidator;
            _currentUser = currentUser;
            _addressesUnitOfWork = addressesUnitOfWork;
            _fileService = fileService;
            _genericService = genericService;
            _dueDiligenceUnitOfWork = dueDiligenceUnitOfWork;
            _sieveProcessor = sieveProcessor;
            _invitationService = invitationService;
            _webHostEnvironment = webHostEnvironment;
            _dataProtectionService = dataProtectionService;
            _ordersUnitOfWork = ordersUnitOfWork;
            _servicesUnitOfWork = servicesUnitOfWork;
            _entityFavouritePracticesUnitOfWork = entityFavouritePracticesUnitOfWork;
            _locationsUnitOfWork = locationsUnitOfWork;
            _locationService = locationService;
            _entitySavedServicesService = entitySavedServicesService;
            _entityUserService = entityUserService;
            _dbContext = dbContext;
            _roleManager = roleManager;
            _authService = authService;
            _identificationsUnitOfWork = identificationsUnitOfWork;
            _userManager = userManager;
            _stripeTransactionsService = stripeTransactionsService;
            _notify = notify;
            _userService = userService;
            _entityNotesUnitOfWork = entityNotesUnitOfWork;
            _bankAccountInfosUnitOfWork = bankAccountInfosUnitOfWork;
            _billableItemsUnitOfWork = billableItemsUnitOfWork;
            _refreshTokenUnitOfWork = refreshTokenUnitOfWork;
            _serviceProvider = serviceProvider;
            _entityUserNotificationsService = entityUserNotificationsService;
            _entityUserNotificationsUnitOfWork = entityUserNotificationsUnitOfWork;
            _entitySettingsUnitOfWork = entitySettingsUnitOfWork;
            _entityUserPreferencesUnitOfWork = entityUserPreferencesUnitOfWork;
        }

        public async Task<OneOf<Response, string, AuthResponse>> UpdateInvitationStatus(InvitationUpdateRequest invitationUpdate)
        {
            var stringEntityId = _dataProtectionService.UnprotectData(invitationUpdate.DecodedEntityId);
            var stringInvitationId = _dataProtectionService.UnprotectData(invitationUpdate.DecodedInvitationId);

            var entityId = Guid.Parse(stringEntityId);
            var invitationId = Guid.Parse(stringInvitationId);

            var entityResult = await _genericService.GetRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsHidden);
            if (entityResult.IsT1) return entityResult.AsT1;
            var entity = entityResult.AsT0;

            var invitationResult = await _genericService.GetRecordExist(_invitationUnitOfWork, i => i.Id == invitationId);
            if (invitationResult.IsT1) return await GetNotFoundLink();

            var invitationRecord = invitationResult.AsT0;

            if (invitationRecord.Status == Status.Approved && invitationRecord.ApplicationUserId is not null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.YouAlreadyAcceptedYourInvitation);
            if (invitationRecord.Status == Status.Declined)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.YouAlreadyDeclinedYourInvitation);

            if (invitationUpdate.InvitationStatus == Status.Approved)
            {
                var result = await _genericService.GetUserByEmail(invitationUpdate.DecodedEmail, false, false);
                var user = result.AsT0;
                var invitationData = new InvitationsData();
                invitationData.Id = invitationId;
                invitationData.EntityId = entityId.ToString();
                invitationData.InvitationDate = invitationRecord.InvitationDate.ToString();
                invitationData.StaffRole = invitationRecord.StaffRole.ToString();
                invitationData.IsProvider = invitationRecord.IsProvider.ToString();

                if (user is not null)
                {
                    // in system  accepted invitation
                    var preInvitedUser = await _entityUserUnitOfWork.ReadRecordByExpressionAsync(e => e.ApplicationUserId == user.Id && e.EntityId == entityId);
                    if (preInvitedUser != null)
                        return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserJoined(invitationUpdate.DecodedEmail));
                    // in system but didnot accept invitation => navigate to dashboard
                    else
                    {
                        var entityUser = new EntityUsers();
                        invitationRecord.Status = Status.Approved;
                        invitationRecord.ApplicationUserId = user.Id;
                        entityUser.IsProvider = await _entityUserService.IsProvider(user.Id);
                        entityUser.EntityId = entityId;
                        entityUser.ApplicationUserId = user.Id;
                        entityUser.IsOwner = false;
                        entityUser.IsApproved = true;
                        entityUser.IsCertified = true;
                        entityUser.IsEnabled = true;
                        entityUser.LastCertifiedDate = DateTime.UtcNow;
                        await _entityUserUnitOfWork.CreateAsync(entityUser);
                        await _entityUserNotificationsService
                            .CreateUserNotificationsInPractice(entityUser.Id);

                        await _invitationUnitOfWork.UpdateAsync(invitationRecord);
                        var roleName = Enum.GetName(typeof(Roles), invitationRecord.StaffRole);
                        var role = _roleManager.FindByNameAsync(roleName).Result;
                        var userRole = new ApplicationUserRole
                        {
                            UserId = user.Id,
                            EntityId = entityId,
                            RoleId = role.Id,
                            CreatedAt = DateTime.UtcNow,
                            IsEnabled = true
                        };
                        _dbContext.Add(userRole);
                        await _dbContext.SaveChangesAsync();
                        bool isCompletedRegister;
                        if (user.Gender == 0)
                            isCompletedRegister = false;
                        else
                            isCompletedRegister = true;
                        if (invitationRecord.IsProvider)
                        {
                            var checkProviderRec = await _identificationsUnitOfWork
                                .ReadRecordByExpressionAsync(i => i.ModelId == user.Id && i.ModelType == EntityType.Individual);
                            if (checkProviderRec is not null)
                                return await _authService.GenerateJwtToken(_authService.CreateTokenClaims, user, entityId, false, isCompletedRegister, null, false);
                            else
                                return await _authService.GenerateJwtToken(_authService.CreateTokenClaims, user, entityId, false, isCompletedRegister, null, true);
                        }
                        return await _authService.GenerateJwtToken(_authService.CreateTokenClaims, user, entityId, false, isCompletedRegister, null, false);
                    }
                }
                //user isnot in the system (navigate to register)
                invitationRecord.Status = Status.Approved;
                await _invitationUnitOfWork.UpdateAsync(invitationRecord);
                return await GetInviteStaffRegistrationLink(invitationData, invitationUpdate.DecodedEmail);
            }
            else if (invitationUpdate.InvitationStatus == Status.Declined)
            {
                invitationRecord.Status = Status.Declined;
                await _invitationUnitOfWork.UpdateAsync(invitationRecord);

                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.UserDeclinedInvitation);
            }
            else
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.StatusShouldBeApprovedOrDeclined);
            }
        }

        public async Task<Response> InviteStaff(InvitationDataDto invitations, Guid entityId)
        {
            List<string> errorMessages = new List<string>();
            var processedEmails = new HashSet<string>();

            var currentUser = _currentUser.GetUserName();
            if (currentUser is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.Invalid);

            var entityResult = await _genericService.GetRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsHidden);
            if (entityResult.IsT1) return entityResult.AsT1;

            var entity = entityResult.AsT0;

            foreach (var invit in invitations.Invitations)
            {
                // Skip duplicate emails
                if (processedEmails.Contains(invit.StaffEmail))
                    continue;

                processedEmails.Add(invit.StaffEmail); // Mark this email as processed

                var preInvitedUser = await _invitationUnitOfWork
                       .ReadRecordByExpressionAsync(i => i.InvitedUserEmail == invit.StaffEmail && i.EntityId == entityId && i.Status == Status.Pending);
                if (preInvitedUser != null)
                {
                    errorMessages.Add(ResponseMessages.AlreadInvited(invit.StaffEmail));
                    continue; // Skip this email if already invited
                }

                var user = await _genericService.GetUserByEmail(invit.StaffEmail, false, true);
                if (user.IsT0)
                {
                    var userAlreadyExist = await _entityUserUnitOfWork.ReadRecordByExpressionAsync(e => e.ApplicationUserId == user.AsT0.Id && e.EntityId == entityId);
                    if (userAlreadyExist != null)
                    {
                        errorMessages.Add(ResponseMessages.UserJoined(invit.StaffEmail));
                        continue; // Skip this email if the user is already part of the entity
                    }
                }

                // If no errors, proceed with creating the invitation
                var invitData = new InvitationsData();
                var invitation = await CreateInvitation(entityId, currentUser, invit);
                invitData.Id = invitation.Id;
                invitData.EntityId = entityId.ToString();
                invitData.EntityName = entity.Name;
                invitData.InvitationDate = invitation.InvitationDate.ToString();
                invitData.StaffRole = invit.StaffRole.ToString();
                invitData.IsProvider = invitation.IsProvider.ToString();
                await _emailService.InviteStaff(new List<string> { invit.StaffEmail! }, invitData, entity.Name);
            }

            if (errorMessages.Count > 0)
            {
                string combinedErrorMessages = string.Join(", ", errorMessages);
                return await _genericService.CreateResponse(ResponseMessages.Error, combinedErrorMessages);
            }

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.InvitationSent);
        }

        public async Task<Response> ResendStaffInvitation(Guid invitationId, bool isAdmin)
        {
            var entityIdSecurityCheck = await _invitationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == invitationId, i => i.EntityId);
            if (entityIdSecurityCheck != Guid.Empty && entityIdSecurityCheck != Guid.Parse(_currentUser.GetEntityId()))
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);
            var checkInvitedUserExist = await _invitationUnitOfWork
                .GetSelectedColumnsByCondition(i => i.Id == invitationId, i => i.ApplicationUser);
            if (checkInvitedUserExist is not null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserAlreadyRegistered);
            var invitationResult = await _genericService.GetRecordExist(_invitationUnitOfWork, i => i.Id == invitationId);
            if (invitationResult.IsT1) return invitationResult.AsT1;
            var invitation = invitationResult.AsT0;

            if (invitation.ResendInvitationDate != null)
            {
                TimeSpan timeDifference = invitation.ResendInvitationDate.Value - DateTime.UtcNow;
                int remainingMinutes = 5 + (int)Math.Floor(timeDifference.TotalMinutes);
                int remainingSeconds = 60 + (int)(timeDifference.TotalSeconds % 60);

                if (invitation.ResendInvitationDate >= DateTime.UtcNow.AddMinutes(-5))
                    return await _genericService.CreateResponse(ResponseMessages.Error, string.Format(ResponseMessages.RetryAfterRemainTime, remainingMinutes, remainingSeconds));
            }
            var user = await _genericService.GetUserByEmail(invitation.InvitedUserEmail, isAdmin, true);

            if (user.IsT0)
            {
                var userAlreadyExist = await _entityUserUnitOfWork.ReadRecordByExpressionAsync(e => e.ApplicationUserId == user.AsT0.Id && e.EntityId == invitation.EntityId);
                if (userAlreadyExist != null)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserJoined(invitation.InvitedUserEmail));
            }
            var entityName = await _invitationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == invitationId, i => i.Entity.Name);

            var invitData = new InvitationsData();

            invitData.Id = invitationId;
            invitData.EntityId = invitation.EntityId.ToString();
            invitData.EntityName = entityName;
            invitData.InvitationDate = invitation.InvitationDate.ToString();
            invitData.StaffRole = invitation.StaffRole.ToString();
            invitData.IsProvider = invitation.IsProvider.ToString();
            if (invitation.EntityId == Guid.Empty)
                await _emailService.InviteSystemAdmin(invitation.InvitedUserEmail, invitation.Id);
            else
                await _emailService.InviteStaff(new List<string> { invitation.InvitedUserEmail! }, invitData, entityName);
            invitation.ResendInvitationDate = DateTime.UtcNow;
            invitation.InvitationDate = DateTime.ParseExact(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            invitation.Status = Status.Pending;
            await _invitationUnitOfWork.UpdateAsync(invitation);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.InvitationSent);
        }

        public async Task<List<EntityForReadDto>> GetAllEntitiesAsync(SieveModel sieveModel)
        {
            var entities = _entityUnitOfWork.ReadUntrackedEntities();
            entities = _sieveProcessor.Apply(sieveModel, entities);
            var entityReadDtos = new List<EntityForReadDto>();

            foreach (var entity in entities)
            {
                var entityPrincipalAddress = await _addressesUnitOfWork.ReadByIdAsync(entity.EntityPrincipalAddressId);
                var entityReadDto = entity.Adapt<EntityForReadDto>();
                entityReadDto.EntityPrincipalAddress = entityPrincipalAddress.Adapt<AddressesForReadDto>();
                if (entity?.EntityImage is not null)
                {
                    var entityImageUrl = await _fileService.GetFileAsync((Guid)entity.EntityImage);
                    entityReadDto.ImageUrl = entityImageUrl.IsT0 ? entityImageUrl.AsT0 : null;
                }
                entityReadDtos.Add(entityReadDto);
            }
            return entityReadDtos;
        }

        public async Task<OneOf<EntityForDetailedReadDto, Response>> GetEntityByIdAsync(Guid id)
        {
            var result = await _genericService.GetRecordExist(_entityUnitOfWork, e => e.Id == id);

            if (result.IsT1)
                return result.AsT1;

            var entity = result.AsT0;

            var entityPrincipalAddress = await _addressesUnitOfWork.ReadByIdAsync(entity.EntityPrincipalAddressId);

            var entityReadDto = entity.Adapt<EntityForDetailedReadDto>();

            entityReadDto.EntityPrincipalAddress = entityPrincipalAddress.Adapt<AddressesForReadDto>();
            entityReadDto.EntityPrincipalAddress.BaseId = entityPrincipalAddress.Id;

            if (entity.EntityType == EntityType.Group)
            {
                var registeredAgentAddress = await _addressesUnitOfWork.ReadByIdAsync((Guid)entity.RegisteredAgentAddressId);
                entityReadDto.RegisteredAgentAddress = registeredAgentAddress.Adapt<AddressesForReadDto>();
                entityReadDto.RegisteredAgentAddress.BaseId = entity.RegisteredAgentAddressId;
            }

            if (entity?.EntityImage is not null)
            {
                var entityImageUrl = await _fileService.GetFileAsync((Guid)entity.EntityImage);
                entityReadDto.ImageUrl = entityImageUrl.IsT0 ? entityImageUrl.AsT0 : null;
            }

            var userId = _currentUser.GetUserId();
            var entityUserId = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(eu => eu.EntityId == id && eu.ApplicationUserId == userId, eu => eu.Id);

            var entityUserPreferences = await _entityUserPreferencesUnitOfWork.GetUserPreferences(entityUserId);

            entityReadDto.IsBannerRead = entityUserPreferences.IsBannerRead;
            entityReadDto.IsCheckListClosed = entityUserPreferences.IsCheckListClosed;

            //check if there is at least one provider in the entity
            var providerExist = await _entityUserUnitOfWork.GetEntityUsersProviders(id);
            entityReadDto.ProviderExist = providerExist.Count > 0;

            return entityReadDto;
        }

        public async Task<OneOf<TechnicalSupportReadDto, Response>> GetTechnicalSupportInfoByEntityIdAsync(Guid id)
        {
            return await _entityUnitOfWork.GetTechnicalSupportInfoByEntityId(id);
        }

        public async Task<OneOf<List<EntitiesToBeJoinedReadDto>, Response>> GetAllEntitiesToBeJoined(string userId)
        {
            var userExist = await _genericService.CheckUserExistsById(userId);
            if (userExist is not null)
                return userExist;
            var entities = await _entityUnitOfWork.GetAllEntitiesToBeJoinedAsync(userId);
            var entityIdsExistsForUser = await _entityUserUnitOfWork.GetEntityIdsExistsForUserAsync(userId);

            var entitiesToBeJoined = new List<EntitiesToBeJoinedReadDto>();
            foreach (var entity in entities)
            {
                var entityToBeJoined = new EntitiesToBeJoinedReadDto();
                if (entity.EntityImage != null)
                {
                    var imageUrl = await _fileService.GetFileAsync((Guid)entity.EntityImage);
                    if (imageUrl.IsT0)
                        entityToBeJoined.EntityImageURL = imageUrl.AsT0;
                    else
                        entityToBeJoined.EntityImageURL = null;
                }
                if (entityIdsExistsForUser.Contains((Guid)entity.BaseId))
                    entityToBeJoined.IsMember = true;

                var address = await _addressesUnitOfWork.GetAddressDetailsByAddressIdAsync(entity.EntityPrincipalAddressId);

                entityToBeJoined.Id = (Guid)entity.BaseId;
                entityToBeJoined.Name = entity.Name;
                entityToBeJoined.Address = address;
                entityToBeJoined.Description = entity.Description;
                if (entity.IdentificationId is not null)
                    entityToBeJoined.JoiningDate = await _dueDiligenceUnitOfWork.GetDueDiligenceApprovalDateByIdentitificationIdAsync((Guid)entity.IdentificationId);
                entitiesToBeJoined.Add(entityToBeJoined);
            }
            return entitiesToBeJoined;
        }

        public async Task<OneOf<DashboardCardsReadDto, Response>> GetEntityDashboardCards(Guid entityId, int days)
        {
            var result = await _genericService.GetRecordExist(_entityUnitOfWork, e => e.Id == entityId);
            if (result.IsT1)
                return result.AsT1;

            return new DashboardCardsReadDto
            {
                NewOrdersCount = _ordersUnitOfWork.GetOrdersCount(OrderStatus.PendingRenderApproval, entityId, days).Result,
                ResultedOrdersCount = _ordersUnitOfWork.GetOrdersCount(OrderStatus.Resulted, entityId, days).Result,
                Revenue = _ordersUnitOfWork.GetOrdersRevenue(entityId, days).Result,
                InProgressOrdersCount = _ordersUnitOfWork.GetInProgressOrders(entityId, days).Result,
                MaxOrdersQuantity = _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == entityId, e => e.MaxOrdersQuantity).Result
            };
        }

        public async Task<OneOf<List<BestSellingServicesReadDto>, Response>> GetBestSellingServices(Guid entityId, int days)
        {
            var result = await _genericService.GetRecordExist(_entityUnitOfWork, e => e.Id == entityId);
            if (result.IsT1)
                return result.AsT1;

            return await _servicesUnitOfWork.GetBestSellingServices(entityId, days);
        }

        public async Task<OneOf<List<TopOrderingProvidersReadDto>, Response>> GetTopOrderingProviders(Guid entityId, int days)
        {
            var result = await _genericService.GetRecordExist(_entityUnitOfWork, e => e.Id == entityId);
            if (result.IsT1)
                return result.AsT1;
            var topProviders = await _ordersUnitOfWork.GetTopOrderingProviders(entityId, days);

            for (int i = 0; i < topProviders.Count; i++)
            {
                var t = topProviders[i];

                var providerImageResult = await _genericService.GetUserById(t.OrderProviderImage, true);
                var providerNameResult = await _genericService.GetUserNameById(t.OrderProviderName);
                t.OrderProviderName = providerNameResult.IsT0 ? providerNameResult.AsT0 : null;

                if (providerImageResult.IsT0)
                {
                    if (providerImageResult.AsT0.UserImage == null)
                    {
                        t.OrderProviderImage = null;
                    }
                    else
                    {
                        var userImagePath = await _fileService.GetFileAsync((Guid)providerImageResult.AsT0.UserImage);
                        t.OrderProviderImage = userImagePath.AsT0;
                    }
                }
            }
            return topProviders;
        }

        public async Task<OneOf<AuthResponse, Response>> EnableOrDisableRenderView(Guid entityId, bool isRenderingEnabled)
        {
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId && e.IsEnabled, null, false);
            if (result is not null)
                return result;
            var entity = await _entityUnitOfWork.ReadByIdAsync(entityId);
            entity.IsRenderingEnabled = isRenderingEnabled;
            await _entityUnitOfWork.UpdateAsync(entity);
            var entityUsersConnectionsIds = await _entityUserService.GetEntityUsersConnectionIds(entityId);
            var notification = new EnableOrDisableRenderViewNotification
            {
                NotifyTo = entityId.ToString(),
                View = Constants.Rendering,
                Action = Constants.RefreshToken,
            };
            foreach (var entityUsersConnectionId in entityUsersConnectionsIds)
                await _notify.Clients.Client(entityUsersConnectionId).NotifyEnableOrDisableRenderViewNotification(notification);
            var user = await _userManager.FindByIdAsync(_currentUser.GetUserId());
            return await _authService.GenerateJwtToken(_authService.CreateTokenClaims, user, entityId, false, true, null, false);
        }

        private async Task<string> GetInviteStaffRegistrationLink(InvitationsData dto, string email)
        {
            var formattedDate = DateTime.Parse(dto.InvitationDate).ToString("yyyy-MM-dd'T'HH:mm:ss");
            return bool.Parse(dto.IsProvider) ? $"{Routes.RegistrationPage(_webHostEnvironment)}?EId={_dataProtectionService.ProtectData(dto.EntityId.ToString())}&InvID={_dataProtectionService.ProtectData(dto.Id.ToString())}&IP={_dataProtectionService.ProtectData(dto.IsProvider.ToString())}&SR={_dataProtectionService.ProtectData(dto.StaffRole.ToString())}&E={email}&IDate={_dataProtectionService.ProtectData(formattedDate)}"
                : $"{Routes.RegistrationPage(_webHostEnvironment)}?EId={_dataProtectionService.ProtectData(dto.EntityId.ToString())}&InvID={_dataProtectionService.ProtectData(dto.Id.ToString())}&SR={_dataProtectionService.ProtectData(dto.StaffRole.ToString())}&E={email}&IDate={_dataProtectionService.ProtectData(formattedDate)}";
        }

        private async Task<string> GetNotFoundLink()
        {
            return $"{Routes.NotFound(_webHostEnvironment)}";
        }

        private async Task<Invitations> CreateInvitation(Guid entityId, string currentUser, InvitationsDto invit)
        {
            var invitation = new Invitations
            {
                Id = Guid.NewGuid(),
                EntityId = entityId,
                InvitationDate = DateTime.ParseExact(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                Status = Status.Pending,
                CreatedAt = DateTime.UtcNow,
                InvitedBy = currentUser,
                InvitedUserEmail = invit.StaffEmail,
                StaffRole = invit.StaffRole,
                IsProvider = invit.IsProvider
            };
            return await _invitationUnitOfWork.CreateAsync(invitation);
        }

        public async Task<Response> RemoveFavouritePractice(Guid entityId, Guid favouritePracticeId)
        {
            var favouritePracticeExists = await _genericService.CheckRecordExist(_entityFavouritePracticesUnitOfWork,
              s => s.EntityId == entityId && !s.Entity.IsHidden && s.FavouritePracticeId == favouritePracticeId, null, false);
            if (favouritePracticeExists is not null)
                return favouritePracticeExists;
            var favouritePracticeRecord = await _entityFavouritePracticesUnitOfWork
                .ReadRecordByExpressionAsync(ef => ef.EntityId == entityId && ef.FavouritePracticeId == favouritePracticeId);
            await _entityFavouritePracticesUnitOfWork.DeleteAsync(favouritePracticeRecord.Id);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Deleted(ResponseMessages.FavouritePractice));
        }

        public async Task<OneOf<List<EntityFavouritePracticesForReadDto>, Response>> EntityFavouritePractices(Guid entityId)
        {
            var checkEntityExists = await _genericService.CheckRecordExist(_entityUnitOfWork,
                   s => s.Id == entityId, null, false);
            if (checkEntityExists is not null)
                return checkEntityExists;
            return await _entityFavouritePracticesUnitOfWork.EntityFavouritePractices(entityId);
        }

        // Gets all providers for a given entity and checks if any are uncertified
        public async Task<OneOf<EntityProvidersToOrderReadDto, Response>> GetEntityUsersProviders(Guid entityId)
        {
            // Check if the entity exists in the system
            var checkEntityExists = await _genericService.CheckRecordExist(
                _entityUnitOfWork,
                s => s.Id == entityId,
                null,
                false
            );

            // If entity doesn't exist, return the error response
            if (checkEntityExists is not null)
                return checkEntityExists;

            // Get all certified and enabled providers for the specified entity
            var providers = await _entityUserUnitOfWork.GetEntityUsersProviders(entityId);

            // Check if the entity has any uncertified providers
            var unCertifiedProvidersExists = await _entityUserUnitOfWork.IsRecordExistByExpressionAsync(
                eu => eu.EntityId == entityId && !eu.IsCertified && eu.IsProvider
            );

            // Return the list of providers and a flag indicating if uncertified providers exist
            return new EntityProvidersToOrderReadDto
            {
                Providers = providers,
                UnCertifiedExists = unCertifiedProvidersExists
            };
        }


        public async Task<OneOf<EntityFavouritePracticeForReadDto, Response>> AddFavouritePractice(EntityFavouritePracticeForCreateDto dto)
        {
            // ---------------------------------------------
            // Step 1: Authorization - Ensure user is acting as themselves
            if (dto.EntityId != Guid.Parse(_currentUser.GetEntityId()))
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            // ---------------------------------------------
            // Step 2: Validate that both entities exist
            if (dto.EntityId == dto.FavouritePracticeId)
                return await _genericService.CreateResponse(ResponseMessages.Error, "Cannot favorite yourself or your own practice.");

            var checkEntityExists = await _genericService.CheckRecordExist(
                _entityUnitOfWork, s => s.Id == dto.EntityId, null, false
            );
            if (checkEntityExists is not null)
                return checkEntityExists;

            var checkFavouriteEntityExists = await _genericService.CheckRecordExist(
                _entityUnitOfWork, s => s.Id == dto.FavouritePracticeId, null, false
            );
            if (checkFavouriteEntityExists is not null)
                return checkFavouriteEntityExists;

            // ---------------------------------------------
            // Step 3: Check if the favorite relationship already exists (including soft-deleted)
            var favoriteRecord = await _entityFavouritePracticesUnitOfWork
                .ReadRecordWithIgnoreQueryFilterByExpressionAsync(
                    ef => ef.EntityId == dto.EntityId
                       && !ef.Entity.IsHidden
                       && ef.FavouritePracticeId == dto.FavouritePracticeId
                );

            if (favoriteRecord != null)
            {
                // Restore relationship if it was soft-deleted
                if (favoriteRecord.IsDeleted)
                {
                    favoriteRecord.IsDeleted = false;
                    await _entityFavouritePracticesUnitOfWork.UpdateAsync(favoriteRecord);
                }
                // Return the (possibly restored) relationship
                return favoriteRecord.Adapt<EntityFavouritePracticeForReadDto>();
            }

            // -----------------------------
            // Step 4: Create new favorite relationship
            var entityFavouritePractice = dto.Adapt<EntityFavouritePractices>();
            var createdFavorite = await _entityFavouritePracticesUnitOfWork.CreateAsync(entityFavouritePractice);

            // -----------------------------
            // Step 5: Return the new relationship
            return createdFavorite.Adapt<EntityFavouritePracticeForReadDto>();
        }

        public async Task<OneOf<PracticeProfileForReadDto, Response>> GetPracticeProfile(Guid practiceId)
        {
            // -----------------------------
            // Step 1: Validate that the practice entity exists
            var checkEntityExists = await _genericService.CheckRecordExist(
                _entityUnitOfWork, s => s.Id == practiceId, null, false
            );
            if (checkEntityExists is not null)
                return checkEntityExists;

            // -----------------------------
            // Step 2: Initialize the profile DTO and populate basic info
            var currentEntityId = _currentUser.GetEntityId();

            var practiceProfile = await _entityUnitOfWork.GetPracticeProfileById(practiceId, Guid.Parse(currentEntityId));

            // -----------------------------
            // Step 3: Add practice image (if available)
            var practiceImageResult = await _entityUnitOfWork.GetEntityImage(practiceId);
            if (!string.IsNullOrEmpty(practiceImageResult))
                practiceProfile.PracticeImage = practiceImageResult;

            // -----------------------------
            // Step 4: Get practice locations
            var practiceLocations = await _locationService.GetLocationsByEntityId(practiceId, null, true);
            practiceProfile.PracticeLocations = practiceLocations.AsT0;

            return practiceProfile;
        }

        public async Task<OneOf<AllPracticesForReadDto, Response>> GetAllPracticesExceptLoggedInPractice(
            Guid entityId,
            SieveModel sieveModel,
            string searchState)
        {
            // ---------------------------------------------
            // Step 1: Validate entity existence
            var checkEntityExists = await _genericService.CheckRecordExist(
                _entityUnitOfWork, s => s.Id == entityId, null, false
            );
            if (checkEntityExists is not null)
                return checkEntityExists;

            // ---------------------------------------------
            // Step 2: Prepare Sieve filtering & count all practices
            var filterModel = new SieveModel
            {
                Filters = sieveModel.Filters,
                Sorts = sieveModel.Sorts
            };
            var count = await _entityUnitOfWork.GetPracticesCountByEntityIdAndFilter(entityId, filterModel);

            // ---------------------------------------------
            // Step 3: Retrieve practices (excluding logged-in)
            var results = await _entityUnitOfWork.GetAllPracticesExceptLoggedInPractice(entityId, sieveModel);

            // ---------------------------------------------
            // Step 4: Enrich practice details (N+1 queries - see enhancement notes)
            foreach (var practice in results)
            {
                // Attach image if present
                if (practice?.PracticeImageId is not null)
                {
                    var practiceImageResult = await _fileService.GetFileAsync((Guid)practice.PracticeImageId);
                    if (practiceImageResult.IsT0)
                        practice.PracticeImage = practiceImageResult.AsT0;
                }
            }

            // ---------------------------------------------
            // Step 5: Apply optional state filter (if provided)
            if (string.IsNullOrWhiteSpace(searchState))
            {
                return new AllPracticesForReadDto
                {
                    Practices = results,
                    Count = count,
                };
            }

            var filtredReuslt = new List<PracticesForReadDto>();
            foreach (var result in results)
            {
                var practiceState = await _addressesUnitOfWork.GetStateName(result.EntityPrincipalAddressId);
                result.PracticeState = practiceState;
                if (!string.IsNullOrWhiteSpace(practiceState) && practiceState.Contains(searchState.Trim()))
                    filtredReuslt.Add(result);
            }

            var filtredCount = filtredReuslt.Count;
            return new AllPracticesForReadDto
            {
                Practices = filtredReuslt,
                Count = filtredCount,
            };
        }

        public Task<string> GetEntityName(Guid entityId)
            => _entityUnitOfWork.GetEntityName(entityId);

        public Task<string> GetDBAName(Guid entityId)
            => _entityUnitOfWork.GetDBAName(entityId);

        public Task<DateTime> GetCreatedAt(Guid entityId)
            => _entityUnitOfWork.GetCreatedAt(entityId);

        private async Task<AddressesForReadDto> GetEntityPrincipalAddressByEntityId(Guid entityId)
        {
            var addressId = await _locationsUnitOfWork.GetEntityPrincipalLocationByEntityId(entityId);
            return await _addressesUnitOfWork.GetAddressDetailsByAddressIdAsync(addressId);
        }

        private async Task<bool> IsFavoritePractice(Guid entityId, Guid favouritePracticeId)
        {
            var favouritePracticeRecord = await _entityFavouritePracticesUnitOfWork
                .ReadRecordByExpressionAsync(es => es.EntityId == entityId
                && es.FavouritePracticeId == favouritePracticeId);
            if (favouritePracticeRecord is null)
                return false;
            else
                return true;
        }

        public async Task<List<EntityResultedOrdersDto>> GetEntitiesRemitsWorkList()
        {
            var entitiesIds = await _entityUnitOfWork.GetAllEntityIds();
            var entityResultedOrdersDtos = new List<EntityResultedOrdersDto>();

            foreach (var entityId in entitiesIds)
            {
                var entityResultedOrdersDto = new EntityResultedOrdersDto();
                entityResultedOrdersDto.EntityId = entityId;
                entityResultedOrdersDto.PracticeName = await _entityUnitOfWork.GetEntityName(entityId);
                entityResultedOrdersDto.EntityImage = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == entityId, e => e.EntityImage);
                if (entityResultedOrdersDto.EntityImage is not null)
                {
                    var imageResult = await _fileService.GetFileAsync((Guid)entityResultedOrdersDto.EntityImage);
                    if (imageResult.IsT0)
                        entityResultedOrdersDto.ImageUrl = imageResult.AsT0;
                }
                var servicesIds = await _servicesUnitOfWork.GetAllServicesIdsByEntityId(entityId);
                var resultedOrdersCount = await _ordersUnitOfWork.GetResultedOrdersCount(servicesIds);
                if (resultedOrdersCount > 0)
                {
                    entityResultedOrdersDto.NumberOfResultedOrders = resultedOrdersCount;
                    entityResultedOrdersDtos.Add(entityResultedOrdersDto);
                }
            }
            return entityResultedOrdersDtos;
        }

        public async Task<OneOf<List<ResultedOrdersDto>, Response>> EntityResultedOrders(Guid entityId)
        {
            var checkEntityExists = await _genericService.CheckRecordExist(_entityUnitOfWork,
                   s => s.Id == entityId, null, false);
            if (checkEntityExists is not null)
                return checkEntityExists;
            var servicesIds = await _servicesUnitOfWork.GetAllServicesIdsByEntityId(entityId);
            var resultedOrdersDtos = new List<ResultedOrdersDto>();
            foreach (var serviceId in servicesIds)
            {
                var orders = await _ordersUnitOfWork.GetResultedOrdersCharge(serviceId);
                foreach (var order in orders)
                {
                    var resultedOrdersDto = new ResultedOrdersDto();
                    resultedOrdersDto.OrderTotalCharged = $"{order.Charge}";
                    resultedOrdersDto.OrderId = order.Id;
                    resultedOrdersDto.OrderNumber = order.OrderNumber;
                    resultedOrdersDto.ServiceFees = order.ServiceFees;
                    resultedOrdersDto.ServiceCharged = $"{order.ServiceCharge}";
                    resultedOrdersDto.PracticeChargeCapacity = $"{order.PracticeChargeCapacity}";
                    resultedOrdersDtos.Add(resultedOrdersDto);
                }
            }
            return resultedOrdersDtos;
        }

        public async Task<bool> IsEntityApproved(Guid entityId)
        {
            var identfireId = await _identificationsUnitOfWork.GetSelectedColumnsByCondition(i => i.EntityId == entityId, i => i.Id);
            var dueDiligenceStatus = await _dueDiligenceUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identfireId, i => i.Status);
            if (dueDiligenceStatus == Status.Approved)
                return true;
            return false;
        }

        public async Task<OneOf<Response, TechnicalSupportReadDto>> GetEntityTechnicalDataFromServiceIdTask(Guid serviceId)
        {
            //get entity from service id
            var entityId = await _servicesUnitOfWork.GetEntityIdByServiceId(serviceId);
            if (entityId == Guid.Empty)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.EntityNotFound);
            //get entity technical data
            var entityTechnicalData = await _entityUnitOfWork.GetTechnicalSupportInfoByEntityId(entityId);
            return entityTechnicalData;
        }

        public async Task<OneOf<List<EntityServicesForReadDto>, Response>> GetEntityServices(Guid entityId, SieveModel sieveModel)
        {
            await _semaphore.WaitAsync();
            try
            {
                var checkEntityExists = await _genericService.CheckRecordExist(_entityUnitOfWork,
                              s => s.Id == entityId, null, false);
                if (checkEntityExists is not null)
                    return checkEntityExists;
                var result = await _servicesUnitOfWork.GetEntityServices(entityId, sieveModel);

                var filtredModel = new SieveModel();
                filtredModel.Filters = sieveModel.Filters;
                filtredModel.Sorts = sieveModel.Sorts;
                if (result.Count > 0)
                {
                    var count = await _servicesUnitOfWork.GetEntityServicesCountByEntityId(entityId, filtredModel);
                    result[0].Count = count;
                }
                return result;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<OneOf<EntityOrdersSettingsDto, Response>> SetOrdersSettings(Guid entityId, EntityOrdersSettingsDto dto)
        {
            var isEntityExist = await CheckEntityExists(entityId);
            if (isEntityExist != null)
                return isEntityExist;
            var entity = await _entityUnitOfWork.ReadByIdAsync(entityId);
            var inProgressOrdersCount = await _ordersUnitOfWork.GetInProgressOrdersCountByEntityId(entityId);
            if (inProgressOrdersCount < dto.MaxOrdersQuantity || dto.MaxOrdersQuantity == 0)
                entity.IsMaxOrdersExceeded = false;
            if (dto.MaxOrdersQuantity > 0 && inProgressOrdersCount >= dto.MaxOrdersQuantity)
                entity.IsMaxOrdersExceeded = true;
            entity.MaxOrdersQuantity = dto.MaxOrdersQuantity;
            var updatedEntity = await _entityUnitOfWork.UpdateAsync(entity);
            return updatedEntity.Adapt<EntityOrdersSettingsDto>();
        }

        public async Task<Response> ChangeEntitySettings<T>(T dto, Guid entityId) where T : EntitySettingsForCreateOrUpdateDto
        {
            var isEntityExist = await CheckEntityExists(entityId);
            if (isEntityExist != null)
                return isEntityExist;
            await _entitySettingsUnitOfWork.ChangeEntitySettings(dto, entityId);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.GlobalServiceLimits));
        }

        public async Task<OneOf<GlobalPracticeLimitForReadDto, Response>> GetGlobalPracticeLimit(Guid entityId)
        {
            var isEntityExist = await CheckEntityExists(entityId);
            if (isEntityExist != null)
                return isEntityExist;
            return await _entitySettingsUnitOfWork.GetGlobalPracticeLimit(entityId);
        }

        public async Task<OneOf<GeneralSettingsForReadDto, Response>> GetGeneralSettings(Guid entityId)
        {
            var isEntityExist = await CheckEntityExists(entityId);
            if (isEntityExist != null)
                return isEntityExist;
            return await _entitySettingsUnitOfWork.GetGeneralSettings(entityId);
        }

        public async Task<List<AllPracticesForAdminReadDto>> GetAllPracticesForAdmin(SieveModel sieveModel)
        {
            var practicesReadDtos = await _entityUnitOfWork.GetAllPracticesForAdmin(sieveModel);

            var filtredModel = new SieveModel();
            filtredModel.Filters = sieveModel.Filters;
            filtredModel.Sorts = sieveModel.Sorts;

            for (int i = 0; i < practicesReadDtos.Count; i++)
            {
                var practice = practicesReadDtos[i];

                var nameResult = await _genericService.GetUserNameById(practice.OwnerName);
                if (nameResult.IsT1) practice.OwnerName = "";
                else practice.OwnerName = nameResult.AsT0;

                practice.PracticeImage = await _entityUnitOfWork.GetEntityImage(practice.Id);
            }
            if (practicesReadDtos.Count > 0)
            {
                var count = await _entityUnitOfWork.GetAllPracticesForAdminCountByFilterAndSort(filtredModel);
                practicesReadDtos[0].Count = count;
            }

            return practicesReadDtos;
        }

        public async Task<Response> UpdatePracticeForAdmin(AllPracticesForAdminUpdateAllDto dtos)
        {
            var result = await _entityUnitOfWork.CheckIdsExistAsync(dtos.practicesForAdminUpdateDtos.Select(pud => pud.Id).ToList());
            if (!result) return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Entity));

            var globalInfo = await _genericService.GetGlobalInfo();
            var MedExchangeCorporateAddress = globalInfo.MedExchangeCorporateAddress.ToString();

            var entitiesToUpdate = new List<Entity>();
            var stripeOrderId = new StripeTransactionsForUpdateLinkStatusDto();
            CancellationToken ct = new CancellationToken();
            var entityNotes = new List<EntityNotes>();
            for (int i = 0; i < dtos.practicesForAdminUpdateDtos.Count; i++)
            {
                var index = dtos.practicesForAdminUpdateDtos[i];
                var entity = await _entityUnitOfWork.ReadByIdAsync(index.Id);

                if (index.IsEnabled == false && entity.IsEnabled == true && entity.IsHidden == true)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.PracticeHasInprogressOrders);
                else if (!index.IsEnabled && entity.IsEnabled && !entity.IsHidden)
                {
                    var entityNote = new EntityNotes();
                    entityNote.EntityId = entity.Id;
                    entityNote.NoteType = NoteType.Disabling;
                    entityNote.Note = index.DisableNote;
                    entityNote = await _entityNotesUnitOfWork.CreateAsync(entityNote);
                    entityNotes.Add(entityNote);
                    var inProgressOrders = await _ordersUnitOfWork
                        .ReadRecordByExpressionAsync(o => (o.OrderedEntityId == index.Id || o.Service.EntityId == index.Id) && (o.Status == OrderStatus.Scheduled || o.Status == OrderStatus.Ordered));

                    if (inProgressOrders is not null)
                    {
                        entity.IsHidden = true;
                        await CancelOrdersAsync(index.Id, ct, stripeOrderId);
                    }
                    else
                    {
                        entity.IsEnabled = index.IsEnabled;
                        entity.IsHidden = true;
                        await CancelOrdersAsync(index.Id, ct, stripeOrderId);
                    }
                }
                else if (index.IsEnabled && (!entity.IsEnabled || entity.IsHidden)) { entity.IsHidden = false; entity.IsEnabled = true; }
                else
                {
                    entity.IsEnabled = index.IsEnabled;
                }

                entitiesToUpdate.Add(entity);
            }
            var updatedPractices = await _entityUnitOfWork.UpdateRangeAsync(entitiesToUpdate);
            var notification = new DisablePracticeNotification();
            var entityUsersConnectionsIds = new List<string>();
            foreach (var updatedPractice in updatedPractices)
            {
                var entityOwnerId = await _entityUserUnitOfWork
                       .GetSelectedColumnsByCondition(eu => eu.EntityId == updatedPractice.Id && eu.IsOwner, eu => eu.ApplicationUserId);
                entityUsersConnectionsIds = await _entityUserService.GetEntityUsersConnectionIds(updatedPractice.Id);
                var userEmail = await _userManager
                    .Users
                    .Where(u => u.Id == entityOwnerId)
                    .Select(u => u.Email)
                    .FirstOrDefaultAsync();
                var userName = await _userService.GetUserName(entityOwnerId);
                var getEntityNote = entityNotes
                    .Where(en => en.EntityId == updatedPractice.Id)
                    .Select(en => en.Note)
                    .FirstOrDefault();
                var entityUserId = await
                    _entityUserUnitOfWork
                    .GetSelectedColumnsByCondition(eu => eu.EntityId == updatedPractice.Id && eu.ApplicationUserId == entityOwnerId, eu => eu.Id);

                if (!updatedPractice.IsEnabled)
                {
                    notification.NotifyTo = updatedPractice.Id.ToString();
                    notification.Action = Constants.LogOut;
                    foreach (var entityUsersConnectionId in entityUsersConnectionsIds)
                        await _notify.Clients.Client(entityUsersConnectionId).NotifyDisablePractice(notification);
                    var isEmailEnabled =
                        await _entityUserNotificationsUnitOfWork
                        .IsEmailEnabled(entityUserId, NotificationReason.PracticeDisabled);
                    if (isEmailEnabled)
                    {
                        var formattedEmailBody = string.Format(ResponseMessages.YourPracticeHasBeenDisabled, userName, updatedPractice.Name, getEntityNote, MedExchangeCorporateAddress);
                        var message = new EmailSender(new string[] { userEmail! }, ResponseMessages.PracticeHasBeenDisabled, formattedEmailBody, nameof(ResponseMessages.YourPracticeHasBeenDisabled));
                        await _emailService.SendEmail(message, ToType.PracticeOwner);
                    }
                }
                if (updatedPractice.IsEnabled && updatedPractice.IsHidden)
                {
                    notification.NotifyTo = updatedPractice.Id.ToString();
                    notification.Action = Constants.RefreshToken;
                    foreach (var entityUsersConnectionId in entityUsersConnectionsIds)
                        await _notify.Clients.Client(entityUsersConnectionId).NotifyDisablePractice(notification);

                    var isEmailEnabled =
                        await _entityUserNotificationsUnitOfWork
                        .IsEmailEnabled(entityUserId, NotificationReason.PracticeDisabled);
                    if (isEmailEnabled)
                    {
                        var formattedEmailBody = string.Format(ResponseMessages.YourPracticeHasBeenDisabledAndStillHasInprogressOrders, userName, updatedPractice.Name, getEntityNote, MedExchangeCorporateAddress);
                        var message = new EmailSender(new string[] { userEmail! }, ResponseMessages.PracticeHasBeenDisabled, formattedEmailBody, nameof(ResponseMessages.YourPracticeHasBeenDisabledAndStillHasInprogressOrders));
                        await _emailService.SendEmail(message, ToType.PracticeOwner);
                    }
                }
                if (updatedPractice.IsEnabled && !updatedPractice.IsHidden)
                {
                    notification.NotifyTo = updatedPractice.Id.ToString();
                    notification.Action = Constants.RefreshToken;
                    foreach (var entityUsersConnectionId in entityUsersConnectionsIds)
                        await _notify.Clients.Client(entityUsersConnectionId).NotifyDisablePractice(notification);
                    var isEmailEnabled =
                        await _entityUserNotificationsUnitOfWork
                        .IsEmailEnabled(entityUserId, NotificationReason.PracticeEnabled);
                    if (isEmailEnabled)
                    {
                        var formattedEmailBody = string.Format(ResponseMessages.YourPracticeHasBeenEnabled, userName, updatedPractice.Name, Routes.LoginPage(_webHostEnvironment), MedExchangeCorporateAddress);
                        var message = new EmailSender(new string[] { userEmail! }, ResponseMessages.PracticeHasBeenEnabled, formattedEmailBody, nameof(ResponseMessages.YourPracticeHasBeenEnabled));
                        await _emailService.SendEmail(message, ToType.PracticeOwner);
                    }
                }
            }
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Entity));
        }

        public async Task<Response> UpdateFessAndMaxChargePracticeForAdmin(EditFessAndMaxChargeForAllPracticesAllDto dtos)
        {
            var result = await _entityUnitOfWork.CheckIdsExistAsync(dtos.practicesForAdminUpdateDtos.Select(pud => pud.Id).ToList());
            if (!result) return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Entity));

            var entitiesToUpdate = new List<Entity>();
            foreach (var dto in dtos.practicesForAdminUpdateDtos)
            {
                var entity = await _entityUnitOfWork.ReadByIdAsync(dto.Id);
                entity.Fees = dto.Fees;
                entity.ServiceChargeCapacity = dto.ServiceChargeCapacity;
                entity.InternalPracticeFees = dto.InternalPracticeFees;
                entity.SupplyFees = dto.SupplyFees;
                entitiesToUpdate.Add(entity);
            }
            await _entityUnitOfWork.UpdateRangeAsync(entitiesToUpdate);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Entity));
        }

        private async Task CancelOrdersAsync(Guid entityId, CancellationToken ct, StripeTransactionsForUpdateLinkStatusDto stripeOrderId)
        {
            var ordersToBeCancelled = await _ordersUnitOfWork
                .ReadRecordsByExpressionAsync(o => (o.OrderedEntityId == entityId || o.Service.EntityId == entityId) &&
                (o.Status == OrderStatus.PendingProviderApproval || o.Status == OrderStatus.PendingPayment || o.Status == OrderStatus.PendingRenderApproval));

            for (int j = 0; j < ordersToBeCancelled.Count; j++)
            {
                var order = ordersToBeCancelled[j];
                stripeOrderId.OrderId = order.Id;
                order.Status = OrderStatus.CancelledByOrderingProvider;

                if (order.OrderedEntityId == entityId)
                    order.CancelledBy = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(eu => eu.EntityId == order.OrderedEntityId && eu.IsOwner == true, eu => eu.ApplicationUserId);

                if (order.OrderedEntityId != entityId)
                    order.CancelledBy = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(eu => eu.EntityId == entityId && eu.IsOwner == true, eu => eu.ApplicationUserId);

                if (order.Status == OrderStatus.PendingRenderApproval)
                    await _stripeTransactionsService.CancelStripeTransactions(stripeOrderId, ct);
            }
        }

        public async Task<OneOf<ImpersonatePracticeUserReadDto, AuthResponse, Response>> ImpersonatePracticeUser(Guid practiceId, ImpersonatePracticeUserDto dto)
        {
            int maxRetryCount = 3;
            int retryCount = 0;

            while (retryCount < maxRetryCount)
            {
                try
                {
                    var userToImpersonate = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(e => e.EntityId == practiceId && e.ApplicationUserId == dto.UserId, e => e.ApplicationUser);

                    if (userToImpersonate is null)
                        return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.User));

                    var impersonatedBy = _currentUser.GetUserId();
                    var logOutTask = Task.Run(async () =>
                    {
                        using (var scope = _serviceProvider.CreateScope())
                        {
                            var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
                            return await authService.LogOut(new RefreshTokenDto { RefreshToken = dto.CurrentRefreshToken });
                        }
                    });

                    var logOut = await logOutTask;
                    if (logOut.IsT0)
                    {
                        if (logOut.AsT0.Status == ResponseMessages.Error)
                            return logOut.AsT0;
                    }
                    if (logOut.IsT1) return logOut.AsT1;

                    return new ImpersonatePracticeUserReadDto
                    {
                        AuthResponse = await _authService.GenerateJwtToken(_authService.CreateTokenClaims, userToImpersonate, practiceId, false, true, impersonatedBy, false),
                        IsAdmin = true
                    };
                }
                catch (DbUpdateConcurrencyException)
                {
                    retryCount++;
                    if (retryCount >= maxRetryCount)
                    {
                        return await _genericService.CreateResponse(ResponseMessages.Error, "Concurrency error occurred. Please try again.");
                    }
                }
            }

            return await _genericService.CreateResponse(ResponseMessages.Error, "Operation failed after multiple attempts.");
        }

        public async Task<OneOf<AuthResponse, Response>> EndEntityImpersonation(ExistImpersonateUserInPracticeDto dto)
        {
            var adminId = _currentUser.ImpersonatedBy();
            var adminUser = await _userManager.FindByIdAsync(adminId);
            if (adminUser is null) return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.User));
            var refreshTokenRec = await _refreshTokenUnitOfWork
                .ReadRecordByExpressionAsync(r => r.Token == dto.CurrentRefreshToken);
            if (refreshTokenRec is not null)
            {
                refreshTokenRec.ExpiresAt = DateTime.UtcNow.AddMinutes(-1);
                refreshTokenRec.IsRevoked = true;
                refreshTokenRec.IsUsed = true;
                await _refreshTokenUnitOfWork.UpdateAsync(refreshTokenRec);
            }
            return await _authService.GenerateJwtToken(_authService.CreateTokenClaims, adminUser, Guid.Empty, true, false, null, false);
        }

        public async Task<List<Practices>> GetAllPracticesName()
            => await _entityUnitOfWork.GetAllPracticesName();

        public async Task<List<Practices>> GetAllPracticesNameExceptEntityId(Guid entityId)
        => await _entityUnitOfWork.GetAllPracticesNameExceptEntityId(entityId);

        public async Task<OneOf<PracticeCheckListDto, Response>> GetPracticeCheckList(Guid practiceId)
        {
            var entity = await _entityUnitOfWork
                .ReadRecordWithIncludesAsync(
                    e => e.Id == practiceId,
                    include => include
                        .Include(e => e.Identifications)
                        .Include(e => e.Services)
                        .Include(e => e.BankAccountInfos)
                        .Include(e => e.BillableItems)
                        .Include(e => e.EntityUsers),
                    disableTracking: true);

            if (entity == null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.EntityNotFound));

            var isDepositMethodExist = entity.BankAccountInfos?.Any() == true;
            var isBillableItemExist = entity.BillableItems?.Any() == true;
            var isServiceExist = entity.Services?.Any() == true;
            var isServicePublished = entity.Services?.Any(s => s.IsPublished) == true;
            var isVerifiedProviderExist = entity.EntityUsers?.Any(eu => eu.IsProvider) == true;

            var isProviderDataCompleted = _identificationsUnitOfWork
                .IsRecordExistByExpressionAsync(i => i.EntityId == null
                && i.ModelId == _currentUser.GetUserId()
                && i.ModelType == EntityType.Individual && i.SelfieImageId != null && i.IdentityImageId != null).Result;

            var isIndividualDataCompleted = _dueDiligenceUnitOfWork
                .IsRecordExistByExpressionAsync(d => d.Identification.EntityId == practiceId
                && d.Identification.ModelType == EntityType.Individual
                && d.Identification.SelfieImageId != null && d.Identification.IdentityImageId != null).Result;
            
            var isPracriceApproved = _dueDiligenceUnitOfWork
                .IsRecordExistByExpressionAsync(d => d.Identification.EntityId == practiceId && d.Status == Status.Approved).Result;

            var isCurrentUserPhoneNumberVerified = _userManager
                .Users
                .Where(u => u.Id == _currentUser.GetUserId())
                .AsSplitQuery()
                .Select(u => u.PhoneNumberConfirmed)
                .FirstOrDefaultAsync().Result;

            return new PracticeCheckListDto
            {
                ProviderDataCompleted = isProviderDataCompleted,
                IndividualDataCompleted = isIndividualDataCompleted,
                Location = true,
                DepositMethod = isDepositMethodExist,
                BillableItems = isBillableItemExist,
                Service = isServiceExist,
                IsServicePublished = isServicePublished,
                PracticeApproval = isPracriceApproved,
                VerifiedProvider = isVerifiedProviderExist,
                IsCurrentUserPhoneNumberVerified = isCurrentUserPhoneNumberVerified,
            };
        }

        public async Task<OneOf<List<PracticeUsersToImpersonateForReadDto>, Response>> GetPracticeUsersToImpersonate(Guid practiceId)
        {
            var checkEntityExists = await _genericService.CheckRecordExist(_entityUnitOfWork,
                 s => s.Id == practiceId, null, false);
            if (checkEntityExists is not null)
                return checkEntityExists;
            return await _entityUserUnitOfWork.GetPracticeUsersToImpersonate(practiceId);
        }

        private async Task<Response> CheckEntityExists(Guid entityId)
        {
            var checkEntityExists = await _genericService.CheckRecordExist(_entityUnitOfWork,
                s => s.Id == entityId, null, false);
            return checkEntityExists;
        }
    }
}