namespace MedExchange.BAL.Domains.DueDiligence.Concretes.Services
{
    public class DueDiligenceService : IDueDiligenceService
    {
        private readonly ICurrentUser _currentUser;
        private readonly IDueDiligenceUnitOfWork _dueDiligenceUnitOfWork;
        private readonly IBaseUnitOfWork<TeamsEntityUsers> _teamsEntityUsersUnitOfWork;
        private readonly ITeamsUnitOfWork _teamsUnitOfWork;
        private readonly IIdentificationUnitOfWork _identificationUnitOfWork;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IEmailService _emailService;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWorks;
        private readonly ISieveProcessor _sieveProcessor;
        private readonly IFileService _fileService;
        private readonly IAddressesUnitOfWork _addressesUnitOfWork;
        private readonly ILocationsUnitOfWork _locationsUnitOfWork;
        private readonly IUserService _userService;
        private readonly IGenericService _genericService;
        private readonly ITaxonomiesUnitOfWork _taxonomiesUnitOfWork;
        private readonly IBaseUnitOfWork<States> _statesUnitOfWork;
        private readonly IHubContext<NotificationHub, INotificationHubClient> _notify;
        private readonly IEntityUserService _entityUserService;
        private readonly IDataProtector _dataProtector;
        private readonly IEntityUserNotificationsUnitOfWork _entityUserNotificationsUnitOfWork;
        private readonly IUserNotificationsUnitOfWork _userNotificationsUnitOfWork;
        private readonly IEntityUserPreferencesUnitOfWork _entityUserPreferencesUnitOfWork;

        public DueDiligenceService(ICurrentUser currentUser,
            IDueDiligenceUnitOfWork dueDiligenceUnitOfWork,
            IIdentificationUnitOfWork identificationUnitOfWork,
            IEntityUnitOfWork entityUnitOfWork,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment webHostEnvironment,
            IEmailService emailService,
            IEntityUserUnitOfWorks entityUserUnitOfWorks,
            ISieveProcessor sieveProcessor,
            IFileService fileService,
            IAddressesUnitOfWork addressesUnitOfWork,
            ILocationsUnitOfWork locationsUnitOfWork,
            IUserService userService,
            IGenericService genericService,
            ITaxonomiesUnitOfWork taxonomiesUnitOfWork,
            IBaseUnitOfWork<States> statesUnitOfWork,
            IHubContext<NotificationHub, INotificationHubClient> notify,
            IEntityUserService entityUserService,
            IDataProtectionProvider dataProtectionProvider,
            IEntityUserNotificationsUnitOfWork entityUserNotificationsUnitOfWork,
            IUserNotificationsUnitOfWork userNotificationsUnitOfWork,
            IBaseUnitOfWork<TeamsEntityUsers> teamsEntityUsersUnitOfWork,
            ITeamsUnitOfWork teamsUnitOfWork,
            IEntityUserPreferencesUnitOfWork entityUserPreferencesUnitOfWork)
        {
            _currentUser = currentUser;
            _dueDiligenceUnitOfWork = dueDiligenceUnitOfWork;
            _identificationUnitOfWork = identificationUnitOfWork;
            _entityUnitOfWork = entityUnitOfWork;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
            _emailService = emailService;
            _entityUserUnitOfWorks = entityUserUnitOfWorks;
            _sieveProcessor = sieveProcessor;
            _fileService = fileService;
            _addressesUnitOfWork = addressesUnitOfWork;
            _locationsUnitOfWork = locationsUnitOfWork;
            _userService = userService;
            _genericService = genericService;
            _taxonomiesUnitOfWork = taxonomiesUnitOfWork;
            _statesUnitOfWork = statesUnitOfWork;
            _notify = notify;
            _entityUserService = entityUserService;
            _dataProtector = dataProtectionProvider.CreateProtector("MedExchange.BAL.IdentificationService");
            _entityUserNotificationsUnitOfWork = entityUserNotificationsUnitOfWork;
            _userNotificationsUnitOfWork = userNotificationsUnitOfWork;
            _teamsEntityUsersUnitOfWork = teamsEntityUsersUnitOfWork;
            _teamsUnitOfWork = teamsUnitOfWork;
            _entityUserPreferencesUnitOfWork = entityUserPreferencesUnitOfWork;
        }

        public async Task<OneOf<DueDiligenceForReadDto, Response>> UpdateDueDiligence(Guid id, DueDiligenceForUpdateDto dueDiligenceDto)
        {
            var result = await _genericService.GetRecordExist(_dueDiligenceUnitOfWork, e => e.Id == id);
            if (result.IsT1) return result.AsT1;
            var record = result.AsT0;
            var dueDiligenceRecord = await _dueDiligenceUnitOfWork.ReadByIdAsync(id);
            var identification = await _identificationUnitOfWork.ReadByIdAsync(dueDiligenceRecord.IdentificationId);
            var entityName = await _identificationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identification.Id, i => i.Entity.Name);

            var globalInfo = await _genericService.GetGlobalInfo();
            var MedExchangeCorporateAddress = globalInfo.MedExchangeCorporateAddress.ToString();

            if (dueDiligenceDto.Status == Status.Approved)
            {
                dueDiligenceDto.DeniedAt = null;
                dueDiligenceDto.DeniedBy = null;
                dueDiligenceDto.ApprovedBy = _currentUser.GetUserId();
                dueDiligenceDto.ApprovedAt = DateTime.UtcNow;
                dueDiligenceDto.IsReDueDiligence = dueDiligenceRecord.IsReDueDiligence;
                identification.IsEnabled = true;
                await _identificationUnitOfWork.UpdateAsync(identification);
                if (identification.EntityId is not null)
                {
                    var entity = await _entityUnitOfWork.ReadByIdAsync((Guid)identification.EntityId);
                    entity.IsApproved = true;
                    entity.IsEnabled = true;
                    entity.IsHidden = false;
                    await _entityUnitOfWork.UpdateAsync(entity);
                }

                if (identification.ModelType == EntityType.Individual)
                {
                    var entityUsersRecords = await _entityUserUnitOfWorks.ReadRecordsByExpressionAsync
                        (eu => eu.ApplicationUserId == identification.ApplicationUserId && eu.IsEnabled == true && eu.IsCertified == true);
                    foreach (var entityUser in entityUsersRecords)
                        entityUser.IsProvider = true;
                    await _entityUserUnitOfWorks.UpdateRangeAsync(entityUsersRecords);

                    // Loop over all associated entities
                    foreach (var entityUsersRecord in entityUsersRecords)
                    {
                        // Check teams associated with current provider if any
                        var teamIds = await _teamsEntityUsersUnitOfWork
                            .GetSelectedColumnsByConditionToListAsync(
                                teu => teu.EntityUserId == entityUsersRecord.Id,
                                teu => teu.TeamId
                            );

                        if (teamIds.Any())
                        {
                            foreach (var teamId in teamIds)
                            {
                                var team = await _teamsUnitOfWork.ReadByIdAsync(teamId);

                                if (team != null && !team.ProviderExists)
                                {
                                    team.ProviderExists = true;
                                    await _teamsUnitOfWork.UpdateAsync(team);

                                    var notification = new UserTeamsProviderNotification
                                    {
                                        NotifyTo = team.EntityId.ToString(),
                                        Action = "RefreshToken"
                                    };

                                    var teamEntityUserIds = await _teamsEntityUsersUnitOfWork.GetSelectedColumnsByConditionToListAsync(teu => teu.TeamId == team.Id, teu => teu.EntityUserId);
                                    var applicationUserIds = await _entityUserUnitOfWorks.GetSelectedColumnsByConditionToListAsync(eu => teamEntityUserIds.Contains(eu.Id), eu => eu.ApplicationUserId);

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

                var user = await _userManager.FindByIdAsync(identification.ApplicationUserId);

                if (user is not null)
                {
                    var checkDiligenceHasParactice = await _identificationUnitOfWork
                        .IsRecordExistByExpressionAsync(i => i.Id == dueDiligenceRecord.IdentificationId && i.EntityId != null);
                    if (checkDiligenceHasParactice)
                    {
                        var entityUserId = await
                         _entityUserUnitOfWorks
                         .GetSelectedColumnsByCondition(eu => eu.ApplicationUserId == user.Id
                         && eu.EntityId == (Guid)identification.EntityId
                         , en => en.Id);
                        bool isEmailEnabled = false;
                        if (dueDiligenceRecord.EntityType == EntityType.Group)
                        {
                            isEmailEnabled =
                                    await _entityUserNotificationsUnitOfWork
                           .IsEmailEnabled(entityUserId, NotificationReason.PracticeVerified);
                        }
                        else
                        {
                            isEmailEnabled =
                                    await _userNotificationsUnitOfWork
                            .IsEmailEnabled(user.Id, NotificationReason.ProviderVerified);
                        }

                        if (isEmailEnabled)
                        {
                            var practiceName = entityName ?? new NamingFormatter()
                            {
                                FirstName = user.FirstName,
                                LastName = user.LastName,
                                NamingFormatterType = "FL"
                            }.ToString();
                            ;
                            var userEmail = user.Email;
                            var formattedEmailBody = string.Format(ResponseMessages.YourEntityHasBeenVerified, practiceName, Routes.LoginPage(_webHostEnvironment), MedExchangeCorporateAddress);
                            var message = new EmailSender(new string[] { userEmail! }, ResponseMessages.EntityHasBeenVerified, formattedEmailBody, nameof(ResponseMessages.YourEntityHasBeenVerified));
                            await _emailService.SendEmail(message, ToType.PracticeOwner);
                        }
                    }
                    else
                    {
                        var isEmailEnabled =
                            await _userNotificationsUnitOfWork
                            .IsEmailEnabled(user.Id, NotificationReason.ProviderVerified);
                        if (isEmailEnabled)
                        {
                            var practiceName = entityName ?? new NamingFormatter()
                            {
                                FirstName = user.FirstName,
                                LastName = user.LastName,
                                NamingFormatterType = "FL"
                            }.ToString();
                            var userEmail = user.Email;
                            var formattedEmailBody = string.Format(ResponseMessages.YourProviderRequestHasBeenVerified, practiceName, Routes.LoginPage(_webHostEnvironment), MedExchangeCorporateAddress);
                            var message = new EmailSender(new string[] { userEmail! }, ResponseMessages.ProviderRequestHasBeenVerified, formattedEmailBody, nameof(ResponseMessages.YourProviderRequestHasBeenVerified));
                            await _emailService.SendEmail(message, ToType.Provider);
                        }
                    }
                }
            }
            else if (dueDiligenceDto.Status == Status.Denied)

            {
                dueDiligenceDto.ApprovedAt = null;
                dueDiligenceDto.ApprovedBy = null;
                dueDiligenceDto.DeniedBy = _currentUser.GetUserId();
                dueDiligenceDto.DeniedAt = DateTime.UtcNow;
                dueDiligenceDto.IsReDueDiligence = dueDiligenceRecord.IsReDueDiligence;
                var user = await _userManager.FindByIdAsync(identification.ApplicationUserId);
                if (user is not null)
                {
                    var checkDiligenceHasPractice = await _identificationUnitOfWork
                        .IsRecordExistByExpressionAsync(i => i.Id == dueDiligenceRecord.IdentificationId && i.EntityId != null);
                    if (checkDiligenceHasPractice)
                    {
                        var entityUserId = await
                         _entityUserUnitOfWorks
                         .GetSelectedColumnsByCondition(eu => eu.ApplicationUserId == user.Id
                          && eu.EntityId == (Guid)identification.EntityId
                         , en => en.Id);
                        bool isEmailEnabled = false;
                        if (dueDiligenceRecord.EntityType == EntityType.Group)
                        {
                            isEmailEnabled =
                                    await _entityUserNotificationsUnitOfWork
                           .IsEmailEnabled(entityUserId, NotificationReason.PracticeDeclined);
                        }
                        else
                        {
                            isEmailEnabled =
                                    await _userNotificationsUnitOfWork
                            .IsEmailEnabled(user.Id, NotificationReason.ProviderDeclined);
                        }
                        if (isEmailEnabled)
                        {
                            var practiceName = entityName ?? new NamingFormatter()
                            {
                                FirstName = user.FirstName,
                                LastName = user.LastName,
                                NamingFormatterType = "FL"
                            }.ToString();
                            var userEmail = user.Email;
                            var formattedEmailBody = string.Format(ResponseMessages.YourEntityHasBeenDeclined, practiceName, dueDiligenceDto.DenialReason, MedExchangeCorporateAddress);
                            var message = new EmailSender(new string[] { userEmail! }, ResponseMessages.EntityHasBeenDeclined, formattedEmailBody, nameof(ResponseMessages.YourEntityHasBeenDeclined));
                            await _emailService.SendEmail(message, ToType.PracticeOwner);
                        }
                    }
                    else
                    {
                        var isEmailEnabled =
                            await _userNotificationsUnitOfWork
                            .IsEmailEnabled(user.Id, NotificationReason.ProviderDeclined);
                        if (isEmailEnabled)
                        {
                            var practiceName = entityName ?? new NamingFormatter() { FirstName = user.FirstName, LastName = user.LastName, NamingFormatterType = "FL" }.ToString();
                            var userEmail = user.Email;
                            var formattedEmailBody = string.Format(ResponseMessages.YourProviderRequestHasBeenDeclined, practiceName, dueDiligenceDto.DenialReason);
                            var message = new EmailSender(new string[] { userEmail! }, ResponseMessages.ProviderRequestHasBeenDeclined, formattedEmailBody, nameof(ResponseMessages.YourProviderRequestHasBeenDeclined));
                            await _emailService.SendEmail(message, ToType.Provider);
                        }
                    }
                }
            }
            dueDiligenceDto.Adapt(record);
            record.Id = id;
            var updatedRecord = await _dueDiligenceUnitOfWork.UpdateAsync(record);
            await NotifyPracticesAndIndividualsAboutDueDiligenceTracking(id, dueDiligenceDto);
            await EntityUsersProvider(id);

            var readDto = new DueDiligenceForReadDto();
            if (identification?.EntityId is not null)
            {
                var entityUserRecords = await _entityUserUnitOfWorks
                .ReadRecordsByExpressionAsync(eu => eu.EntityId == identification.EntityId);
                foreach (var entityUserRecord in entityUserRecords)
                {
                    await _entityUserPreferencesUnitOfWork.ChangeUserPreferences(new UserPreferenceForCreateOrUpdateDto
                    {
                        EntityUserId = entityUserRecord.Id,
                        Key = nameof(UserPreferencesForReadDto.IsBannerRead),
                        Value = Convert.ToInt32(false).ToString()
                    });
                }
                readDto.Fee = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == (Guid)identification.EntityId, e => e.Fees);
                readDto.ShowFeeToaster = true;
                readDto.PracticeName = entityName;
                readDto.PracticeId = (Guid)identification.EntityId;
            }
            else
                readDto.ShowFeeToaster = false;
            return readDto;
        }

        public async Task EntityUsersProvider(Guid id)
        {
            var dueDiligenceRecord = await _dueDiligenceUnitOfWork.ReadByIdAsync(id);
            if (dueDiligenceRecord.Status == Status.Approved && dueDiligenceRecord.EntityType == EntityType.Individual)
            {
                var identification = await _identificationUnitOfWork.ReadByIdAsync(dueDiligenceRecord.IdentificationId);
                var entityUsers = await _entityUserUnitOfWorks.ReadRecordsByExpressionAsync(eu => eu.ApplicationUserId == identification.ApplicationUserId);
                foreach (var entityUser in entityUsers)
                {
                    entityUser.IsProvider = true;
                }
                await _entityUserUnitOfWorks.UpdateRangeAsync(entityUsers);
            }
        }

        public async Task<VerificationQueuesForReadDto> GetVerificationQueues(SieveModel sieveModel)
        {
            var verificationQueues = await _dueDiligenceUnitOfWork.GetAllDueDiligenceQueue(sieveModel);
            var addressDetails = new AddressesForReadDto();
            foreach (var verificationQueue in verificationQueues.Item1)
            {
                verificationQueue.UserName = await _userService.GetUserName(verificationQueue.Identification.ApplicationUserId);
                if (verificationQueue?.Entity is null)
                    verificationQueue.Entity = new EntityForReadDto();
                if (verificationQueue?.Entity?.Id != null)
                {
                    if (verificationQueue?.Entity?.EntityImage != null)
                    {
                        var imageResult = await _fileService.GetFileAsync((Guid)verificationQueue.Entity.EntityImage);
                        if (imageResult.IsT0)
                            verificationQueue.Entity.ImageUrl = imageResult.AsT0;
                    }
                }
                else
                    verificationQueue.Entity.ImageUrl = await _userService.GetUserImage(verificationQueue.Identification.ApplicationUserId);

                if (verificationQueue?.Entity?.EntityPrincipalAddressId != Guid.Empty && verificationQueue?.Entity?.EntityPrincipalAddressId != null)
                {
                    addressDetails = await _addressesUnitOfWork
                  .GetAddressDetailsByAddressIdAsync(verificationQueue.Entity.EntityPrincipalAddressId);
                    verificationQueue.Entity.EntityPrincipalAddress = addressDetails.Adapt(verificationQueue.Entity.EntityPrincipalAddress);
                }
                else
                {
                    var addressId = await _locationsUnitOfWork.GetSelectedColumnsByCondition(l => l.ProviderId == verificationQueue.Identification.ApplicationUserId, l => l.AddressId);
                    verificationQueue.Entity.EntityPrincipalAddressId = addressId;
                    addressDetails = await _addressesUnitOfWork
                   .GetAddressDetailsByAddressIdAsync(addressId);
                    verificationQueue.Entity.EntityPrincipalAddress = addressDetails.Adapt(verificationQueue.Entity.EntityPrincipalAddress);
                }
                verificationQueue.Entity.CreatedAt = verificationQueue.CreatedAt;
                verificationQueue.Entity.OwnerEmail = await _userService.GetUserEmail(verificationQueue.Identification.ApplicationUserId);
            }
            var filtredModel = new SieveModel();
            filtredModel.Filters = sieveModel.Filters;
            
            return new VerificationQueuesForReadDto
            {
                VerificationQueues = verificationQueues.Item1,
                Count = verificationQueues.Item2
            };
        }

        private async Task NotifyPracticesAndIndividualsAboutDueDiligenceTracking(Guid id, DueDiligenceForUpdateDto dueDiligenceDto)
        {
            var dueDiligenceRecord = await _dueDiligenceUnitOfWork.ReadByIdAsync(id);
            var identification = await _identificationUnitOfWork.ReadByIdAsync(dueDiligenceRecord.IdentificationId);
            var notification = new DueDiligenceTrackingNotification();
            if (dueDiligenceDto.Status == Status.Approved)
            {
                if (identification.ModelType == EntityType.Group)
                {
                    notification.NotifyTo = identification.EntityId.ToString();
                    notification.Action = Constants.RefreshToken;
                    await SendNotifyToEntityUsers((Guid)identification.EntityId, notification);
                }
                if (identification.ModelType == EntityType.Individual)
                {
                    notification.Action = Constants.RefreshToken;
                    var connectionId = await _userService.GetUserConnectionId(identification.ModelId);
                    await _notify.Clients.Client(connectionId).NotifyDueDiligenceTracking(notification);
                }
            }
            else if (dueDiligenceDto.Status == Status.Denied)
            {
                if (identification.ModelType == EntityType.Group)
                {
                    notification.NotifyTo = identification.EntityId.ToString();
                    notification.Action = Constants.RefreshToken;
                    await SendNotifyToEntityUsers((Guid)identification.EntityId, notification);
                }
                if (identification.ModelType == EntityType.Individual)
                {
                    notification.Action = Constants.RefreshToken;
                    var connectionId = await _userService.GetUserConnectionId(identification.ModelId);
                    await _notify.Clients.Client(connectionId).NotifyDueDiligenceTracking(notification);
                }
            }
        }

        public async Task<OneOf<DueDiligenceInfoForOneReadDto, Response>> GetVerificationQueuesById(Guid id)
        {
            var result = await _genericService.CheckRecordExist(_dueDiligenceUnitOfWork, e => e.Id == id, null, false);
            if (result is not null)
                return result;
            var verificationQueue = await _dueDiligenceUnitOfWork.GetDueDiligenceById(id);
            if (verificationQueue.EntityType == EntityType.Individual)
                verificationQueue.UserName = await _userService.GetUserName(verificationQueue.Identification.ApplicationUserId);
            else
            {
                var userId = await _entityUserUnitOfWorks.GetSelectedColumnsByCondition(eu => eu.EntityId == verificationQueue.Entity.Id
                , eu => eu.ApplicationUserId);
                verificationQueue.UserName = await _userService.GetUserName(userId);
            }
            foreach (var taxonomi in verificationQueue.AssignTaxonomies)
            {
                taxonomi.Label = await _taxonomiesUnitOfWork
                    .GetSelectedColumnsByCondition(t => t.Key == taxonomi.TaxonomyId, t => t.Label);
            }
            foreach (var midicalLicence in verificationQueue.MedicalLicenses)
            {
                midicalLicence.State = await _statesUnitOfWork
                    .GetSelectedColumnsByCondition(s => s.Id == midicalLicence.StateId, s => s.Name);
            }
            var addressDetails = new AddressesForReadDto();
            if (verificationQueue?.Entity is null)
                verificationQueue.Entity = new EntityForDetailedReadDto();
            if (verificationQueue?.Entity?.Id != Guid.Empty && verificationQueue?.Entity?.EntityImage != null)
            {
                var imageResult = await _fileService.GetFileAsync((Guid)verificationQueue.Entity.EntityImage);
                if (imageResult.IsT0)
                    verificationQueue.Entity.ImageUrl = imageResult.AsT0;
            }
            else
            {
                verificationQueue.Entity.ImageUrl = await _userService.GetUserImage(verificationQueue.Identification.ApplicationUserId);
            }
            if (verificationQueue?.Entity?.EntityPrincipalAddressId != Guid.Empty)
            {
                addressDetails = await _addressesUnitOfWork
              .GetAddressDetailsByAddressIdAsync(verificationQueue.Entity.EntityPrincipalAddressId);
                verificationQueue.Entity.EntityPrincipalAddress = addressDetails.Adapt(verificationQueue.Entity.EntityPrincipalAddress);
            }
            else
            {
                var addressId = await _locationsUnitOfWork.GetSelectedColumnsByCondition(l => l.ProviderId == verificationQueue.Identification.ApplicationUserId, l => l.AddressId);
                verificationQueue.Entity.EntityPrincipalAddressId = addressId;
                addressDetails = await _addressesUnitOfWork
               .GetAddressDetailsByAddressIdAsync(addressId);
                verificationQueue.Entity.EntityPrincipalAddress = addressDetails.Adapt(verificationQueue.Entity.EntityPrincipalAddress);
            }

            if (verificationQueue?.Identification?.IdentityImageId is not null)
            {
                var identityId = _dataProtector.Unprotect(verificationQueue.Identification.IdentityImageId);
                var identityImgResult = await _fileService.GetFileBase64Async(Guid.Parse(identityId));
                if (identityImgResult.IsT0)
                    verificationQueue.Identification.IdentityImage = identityImgResult.AsT0;
            }
            if (verificationQueue?.Identification?.SelfieImageId is not null)
            {
                var selfieId = _dataProtector.Unprotect(verificationQueue.Identification.SelfieImageId);
                var selfieResult = await _fileService.GetFileBase64Async(Guid.Parse(selfieId));
                if (selfieResult.IsT0)
                    verificationQueue.Identification.SelfieImage = selfieResult.AsT0;
            }
            verificationQueue.Entity.CreatedAt = verificationQueue.CreatedAt;

            return verificationQueue;
        }

        private async Task SendNotifyToEntityUsers(Guid entityId, DueDiligenceTrackingNotification notification)
        {
            var entityUsersConnectionsIds = await _entityUserService.GetEntityUsersConnectionIds((Guid)entityId);
            foreach (var entityUserConnectionId in entityUsersConnectionsIds)
                await _notify.Clients.Client(entityUserConnectionId).NotifyDueDiligenceTracking(notification);
        }
    }
}