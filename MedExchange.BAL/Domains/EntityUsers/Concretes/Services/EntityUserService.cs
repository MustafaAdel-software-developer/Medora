namespace MedExchange.BAL.Domains.EntityUser.Concretes.Services
{
    public class EntityUserService : IEntityUserService
    {
        private readonly IGenericService _genericService;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWorks;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly ISieveProcessor _sieveProcessor;
        private readonly IFileService _fileService;
        private readonly IUserService _userService;
        private readonly IDueDiligenceUnitOfWork _dueDiligenceUnitOfWork;
        private readonly IIdentificationUnitOfWork _identificationUnitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IHubContext<NotificationHub, INotificationHubClient> _notify;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IInvitationUnitOfWork _invitationUnitOfWork;
        private readonly IJoiningRequestsUnitOfWork _joiningRequestsUnitOfWork;
        private readonly IEmailService _emailService;
        private readonly IEntityUserNotificationsUnitOfWork _entityUserNotificationsUnitOfWork;
        private readonly ITwilioSmsService _twilioSmsService;
        private readonly IBaseUnitOfWork<TeamsEntityUsers> _teamsEntityUsersUnitOfWork;
        private readonly IOrdersUnitOfWork _ordersUnitOfWork;
        private readonly ITeamsService _teamsService;
        private readonly INotificationAuditLogUnitOfWork _notificationAuditLogUnitOfWork;
        private readonly IEntityUserPreferencesUnitOfWork _entityUserPreferencesUnitOfWork;

        public EntityUserService(IGenericService genericService, IEntityUserUnitOfWorks entityUserUnitOfWorks,
            RoleManager<ApplicationRole> roleManager, ApplicationDbContext context, IEntityUnitOfWork entityUnitOfWork,
            ISieveProcessor sieveProcessor, IFileService fileService, IUserService userService,
            IDueDiligenceUnitOfWork dueDiligenceUnitOfWork, IIdentificationUnitOfWork identificationUnitOfWork,
            ICurrentUser currentUser, IHubContext<NotificationHub, INotificationHubClient> notify, UserManager<ApplicationUser> userManager,
            IInvitationUnitOfWork invitationUnitOfWork, IJoiningRequestsUnitOfWork joiningRequestsUnitOfWork, IEmailService emailService,
            IEntityUserNotificationsUnitOfWork entityUserNotificationsUnitOfWork, ITwilioSmsService twilioSmsService,
            IBaseUnitOfWork<TeamsEntityUsers> teamsEntityUsersUnitOfWork, IOrdersUnitOfWork ordersUnitOfWork, ITeamsService teamsService, INotificationAuditLogUnitOfWork notificationAuditLogUnitOfWork,
            IEntityUserPreferencesUnitOfWork entityUserPreferencesUnitOfWork)
        {
            _genericService = genericService;
            _entityUserUnitOfWorks = entityUserUnitOfWorks;
            _roleManager = roleManager;
            _context = context;
            _entityUnitOfWork = entityUnitOfWork;
            _sieveProcessor = sieveProcessor;
            _userService = userService;
            _fileService = fileService;
            _dueDiligenceUnitOfWork = dueDiligenceUnitOfWork;
            _identificationUnitOfWork = identificationUnitOfWork;
            _currentUser = currentUser;
            _notify = notify;
            _userManager = userManager;
            _invitationUnitOfWork = invitationUnitOfWork;
            _joiningRequestsUnitOfWork = joiningRequestsUnitOfWork;
            _emailService = emailService;
            _entityUserNotificationsUnitOfWork = entityUserNotificationsUnitOfWork;
            _twilioSmsService = twilioSmsService;
            _teamsEntityUsersUnitOfWork = teamsEntityUsersUnitOfWork;
            _ordersUnitOfWork = ordersUnitOfWork;
            _teamsService = teamsService;
            _notificationAuditLogUnitOfWork = notificationAuditLogUnitOfWork;
            _entityUserPreferencesUnitOfWork = entityUserPreferencesUnitOfWork;
        }

        public async Task<OneOf<List<EntityUsersForReadDto>, Response>> GetEntityUsers(Guid entityId, SieveModel sieveModel)
        {
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsHidden, ResponseMessages.Entity, false);
            if (result is not null) return result;

            var entityUsersResult = await _entityUserUnitOfWorks.GetEntityUsers(entityId, sieveModel);
            var entityUsersForReadDtos = new List<EntityUsersForReadDto>();
            foreach (var entityUser in entityUsersResult)
            {
                var userResult = await _genericService.GetUserById(entityUser.ApplicationUserId, false);
                var user = userResult.AsT0;
                if (user is not null)
                {
                    var fullName = new NamingFormatter() { FirstName = user.FirstName, LastName = user.LastName, NamingFormatterType = "FL" }.ToString();

                    // TODO: Create a Role Service to encapsulate this code.
                    var roleId = await _context.UserRoles
                        .Where(ur => ur.UserId == entityUser.ApplicationUserId && ur.EntityId == entityUser.EntityId)
                        .Select(ur => ur.RoleId)
                        .FirstOrDefaultAsync();
                    var roleName = string.Empty;
                    var role = await _roleManager.FindByIdAsync(roleId);

                    if (role is not null)
                        roleName = role.Name;

                    var entityUsersForReadDto = new EntityUsersForReadDto
                    {
                        ApplicationUserId = entityUser.ApplicationUserId,
                        EntityUserId = entityUser.Id,
                        Name = fullName,
                        LastCertifiedDate = entityUser.LastCertifiedDate,
                        Role = roleName,
                        IsCertified = entityUser.IsCertified,
                        IsEnabled = entityUser.IsEnabled,
                        Email = await _userService.GetUserEmail(entityUser.ApplicationUserId),
                        IsOwner = entityUser.IsOwner,
                        IsInvitedAsAProvider = entityUser.IsInvitedAsAProvider
                    };

                    if (user.UserImage == null)
                        entityUsersForReadDto.UserImage = null;
                    else
                    {
                        var userImagePath = await _fileService.GetFileAsync((Guid)user.UserImage);
                        if (userImagePath.IsT1)
                            return userImagePath.AsT1;

                        if (userImagePath.AsT0 == null)
                            entityUsersForReadDto.UserImage = null;
                        entityUsersForReadDto.UserImage = userImagePath.AsT0;
                    }

                    entityUsersForReadDtos.Add(entityUsersForReadDto);
                }
            }

            var filteredEntityUsersForReadDtos = _sieveProcessor.Apply(sieveModel, entityUsersForReadDtos.AsQueryable()).ToList();

            return filteredEntityUsersForReadDtos;
        }

        public async Task<OneOf<List<InvitationsAsAProviderDto>, Response>> GetInvitedUsersAsAProviderByEntityId(Guid entityId)
        {
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsHidden, ResponseMessages.Entity, false);
            if (result is not null) return result;
            var invitedUserIds = await _invitationUnitOfWork.GetInvitedUsersAsAProviderByEntityId(entityId);
            var entityUsers = await _entityUserUnitOfWorks
                .GetSelectedColumnsByConditionToListAsync(eu => eu.EntityId == entityId && eu.IsEnabled, eu => eu.ApplicationUserId);
            foreach (var entityUser in entityUsers)
            {
                var identificationRec = await _identificationUnitOfWork
                    .IsRecordExistByExpressionAsync(i => i.ModelId == entityUser && i.ModelType == EntityType.Individual);
                invitedUserIds.Add(entityUser);
            }
            var invitedUsersAsAProviderDtos = new List<InvitationsAsAProviderDto>();
            foreach (var invitedUserId in invitedUserIds)
            {
                var invitedUsersAsAProviderDto = new InvitationsAsAProviderDto();
                var userResult = await _genericService.GetUserById(invitedUserId, false);
                var user = userResult.AsT0;
                if (user is ApplicationUser)
                {
                    var fullName = new NamingFormatter() { FirstName = user.FirstName, LastName = user.LastName, NamingFormatterType = "FL" }.ToString();
                    var email = await _userService.GetUserEmail(invitedUserId);
                    invitedUsersAsAProviderDto.UserId = invitedUserId;
                    invitedUsersAsAProviderDto.FullName = fullName;
                    invitedUsersAsAProviderDto.Email = email;
                }
                var identifierRecord = await _identificationUnitOfWork
                    .ReadRecordByExpressionAsync(i => i.ModelId == invitedUserId && i.ModelType == EntityType.Individual);
                if (identifierRecord is not null)
                {
                    invitedUsersAsAProviderDto.IdentificationId = identifierRecord.Id;
                    var checkCompleteProviderIdentity = await _identificationUnitOfWork
                    .IsRecordExistByExpressionAsync(i => i.ModelId == invitedUserId
                    && i.ModelType == EntityType.Individual
                    && i.IdentityImageId != null && i.SelfieImageId != null);
                    if (!checkCompleteProviderIdentity)
                        invitedUsersAsAProviderDto.Status = Enum.GetName(typeof(Status), Status.InComplete);
                    else
                    {
                        var dueDiligenceRecordStatus = await _dueDiligenceUnitOfWork
                            .GetSelectedColumnsByCondition(d => d.IdentificationId == identifierRecord.Id, d => d.Status);
                        invitedUsersAsAProviderDto.Status = Enum.GetName(typeof(Status), dueDiligenceRecordStatus);
                    }
                    var isReDueDiligence = await _dueDiligenceUnitOfWork.
                        GetSelectedColumnsByCondition(d => d.IdentificationId == identifierRecord.Id, d => d.IsReDueDiligence);
                    invitedUsersAsAProviderDto.IsReDueDiligence = isReDueDiligence;
                }
                else
                    invitedUsersAsAProviderDto.Status = Enum.GetName(typeof(Status), Status.Null);
                invitedUsersAsAProviderDtos.Add(invitedUsersAsAProviderDto);
            }
            return invitedUsersAsAProviderDtos;
        }

        public async Task<OneOf<EntityUserWithCertificationDto, Response>> GetUserEntitiesById(string userId)
        {
            var result = await _genericService.GetUserById(userId, true);
            if (result.IsT1) return result.AsT1;
            var entities = await _entityUserUnitOfWorks.GetUserEntitiesById(userId);
            var isUserUnCertified = await _entityUserUnitOfWorks.IsRecordExistByExpressionAsync(eu => eu.ApplicationUserId == userId && !eu.IsCertified);
            return new EntityUserWithCertificationDto { Entities = entities, UnCertifiedExists = isUserUnCertified };
        }

        public async Task<bool> IsProvider(string userId)
        {
            var identifierRec = await _identificationUnitOfWork
                .ReadRecordByExpressionAsync(i => i.ApplicationUserId == userId && i.ModelType == EntityType.Individual);
            if (identifierRec is not null)
            {
                var dueDiligenceStatus = await _dueDiligenceUnitOfWork
                    .GetSelectedColumnsByCondition(d => d.IdentificationId == identifierRec.Id, d => d.Status);
                if (dueDiligenceStatus == Status.Approved)
                    return true;
            }
            return false;
        }

        public async Task<Response> UpdateStaff(Guid id, EntityUserForUpdateDto entityUserDto)
        {
            var currentUserId = _currentUser.GetUserId();
            var entityUserEntityId = await _entityUserUnitOfWorks.GetSelectedColumnsByCondition(eu => eu.Id == id, eu => eu.EntityId);
            if (entityUserEntityId != Guid.Parse(_currentUser.GetEntityId()))
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var entityUserRecord = await _entityUserUnitOfWorks
               .ReadRecordByExpressionAsync(eu => eu.Id == id && !eu.Entity.IsHidden);

            if (entityUserRecord is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Staff));

            if (entityUserRecord.IsOwner)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ActionOnPracticeOwner);

            if (entityUserRecord.ApplicationUserId == currentUserId)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ActionOnYourself);

            var userId = entityUserRecord.ApplicationUserId;
            var entityId = entityUserRecord.EntityId;

            switch (entityUserDto.IsCertified)
            {
                case true when entityUserDto.IsEnabled:
                    {
                        entityUserDto.LastCertifiedDate = DateTime.UtcNow;
                        break;
                    }

                case false when entityUserDto.IsEnabled == false:
                    {
                        var user = await _userManager.FindByIdAsync(userId);
                        user.ExpiresAllTokensIssuedBefore = DateTime.UtcNow.AddMinutes(-1);
                        await _userManager.UpdateAsync(user);
                        entityUserDto.LastCertifiedDate = entityUserRecord.LastCertifiedDate;
                        var notification = new UserTrackingNotification
                        {
                            NotifyTo = entityId.ToString(),
                            Action = Constants.LogOut
                        };
                        await _notify.Clients.Client(user.ConnectionId).NotifyUserTracking(notification);
                        break;
                    }
            }
            return null;
        }

        public async Task<Response> UpdateEntityUserRole(EntityUserRoleForUpdateDto dto)
        {
            if (dto.EntityId != Guid.Parse(_currentUser.GetEntityId()))
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var currentUserId = _currentUser.GetUserId();
            var entityUserRecord = await _entityUserUnitOfWorks
               .ReadRecordByExpressionAsync(eu =>
               eu.EntityId == dto.EntityId && eu.ApplicationUserId == dto.ApplicationUserId && eu.IsEnabled == true && eu.IsCertified == true && !eu.Entity.IsHidden);
            if (entityUserRecord is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Staff));

            if (entityUserRecord.IsOwner)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ActionOnPracticeOwner);

            if (entityUserRecord.ApplicationUserId == currentUserId)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ActionOnYourself);
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"DELETE FROM [identity].UserRoles WHERE UserId = {dto.ApplicationUserId} AND EntityId = {dto.EntityId}");
            await _context.SaveChangesAsync();
            var user = await _userManager.FindByIdAsync(dto.ApplicationUserId);
            user.ExpiresAllTokensIssuedBefore = DateTime.UtcNow.AddSeconds(-30);
            await _userManager.UpdateAsync(user);
            var roleName = Enum.GetName(typeof(Roles), dto.Role);
            var role = await _roleManager.FindByNameAsync(roleName);
            var userRole = new ApplicationUserRole
            {
                RoleId = role.Id,
                UserId = entityUserRecord.ApplicationUserId,
                EntityId = entityUserRecord.EntityId,
                CreatedAt = DateTime.UtcNow,
                IsEnabled = true
            };
            await _context.AddAsync(userRole);
            await _context.SaveChangesAsync();
            if (dto.Role == Roles.Admin)
            {
                var entityUserProvider = await _entityUserUnitOfWorks
                   .GetSelectedColumnsByCondition(eu => eu.ApplicationUserId == dto.ApplicationUserId && eu.EntityId == dto.EntityId, eu => new
                   {
                       eu.IsProvider,
                       eu.Id
                   });
                if (!entityUserProvider.IsProvider)
                {
                    var entityUserTeamsIds = await _teamsEntityUsersUnitOfWork.GetSelectedColumnsByConditionToListAsync(t =>
                        t.EntityUserId == entityUserProvider.Id && t.Teams.EntityId == dto.EntityId, teu => teu.Id);
                    await _teamsEntityUsersUnitOfWork.DeleteRange(entityUserTeamsIds);
                }
            }
            var notification = new UserTrackingNotification
            {
                NotifyTo = dto.EntityId.ToString(),
                Action = Constants.RefreshToken,
                Event = Constants.RoleUpdated
            };
            var userConnectionId = await _userService.GetUserConnectionId(dto.ApplicationUserId);
            await _notify.Clients.Client(userConnectionId).NotifyUserTracking(notification);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated($"{ResponseMessages.User} {ResponseMessages.Role}"));
        }

        public async Task<Response> RemoveStaff(Guid id)
        {
            var entityUserEntityId = await _entityUserUnitOfWorks.GetSelectedColumnsByCondition(
                eu => eu.Id == id,
                eu => eu.EntityId
            );

            if (entityUserEntityId != Guid.Parse(_currentUser.GetEntityId()))
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var currentUserId = _currentUser.GetUserId();
            var entityUserRecord = await _entityUserUnitOfWorks
                .ReadRecordByExpressionAsync(eu => eu.Id == id && !eu.Entity.IsHidden);

            if (entityUserRecord is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Staff));

            if (entityUserRecord.IsOwner)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ActionOnPracticeOwner);

            if (entityUserRecord.ApplicationUserId == currentUserId)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ActionOnYourself);

            var user = await _userManager.FindByIdAsync(entityUserRecord.ApplicationUserId);

            // Check and delete TeamEntityUser records
            var teamEntityUsersIds = await _teamsEntityUsersUnitOfWork
                .GetSelectedColumnsByConditionToListAsync(teu => teu.EntityUserId == id, teu => teu.Id);

            if (teamEntityUsersIds.Any())
                await _teamsEntityUsersUnitOfWork.DeleteRange(teamEntityUsersIds);

            var joiningRequestRec = await _joiningRequestsUnitOfWork
                .ReadRecordByExpressionAsync(j => j.ApplicationUserId == entityUserRecord.ApplicationUserId && j.EntityId == entityUserRecord.EntityId);

            if (joiningRequestRec is not null)
                await _joiningRequestsUnitOfWork.DeleteAsync(joiningRequestRec.Id);

            var invitationRec = await _invitationUnitOfWork
                .ReadRecordByExpressionAsync(i => i.EntityId == entityUserRecord.EntityId && i.InvitedUserEmail == user.Email);

            if (invitationRec is not null)
                await _invitationUnitOfWork.DeleteAsync(invitationRec.Id);

            user.ExpiresAllTokensIssuedBefore = DateTime.UtcNow.AddMinutes(-1);
            await _userManager.UpdateAsync(user);

            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"DELETE FROM [identity].UserRoles WHERE UserId = {user.Id} AND EntityId = {entityUserRecord.EntityId}"
            );
            await _context.SaveChangesAsync();

            var notification = new UserTrackingNotification
            {
                NotifyTo = entityUserRecord.EntityId.ToString(),
                Action = Constants.LogOut
            };

            await _notify.Clients.Client(user.ConnectionId).NotifyUserTracking(notification);

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.User));
        }

        public async Task<List<string>> GetEntityUsersConnectionIds(Guid entityId)
        {
            var entityUsersIds = await _entityUserUnitOfWorks.GetEntityUsersIds(entityId);
            var connectionIds = new List<string>();
            foreach (var entityUserId in entityUsersIds)
            {
                var userConnectionId = await _userService.GetUserConnectionId(entityUserId);
                connectionIds.Add(userConnectionId);
            }
            return connectionIds;
        }

        public async Task SendEmailToPracticeStaff(Guid practiceId, string emailSubject, string emailContent, string nameOf, Guid orderId,
            NotificationReason notificationReason,
            NotificationToRenderingOrOrderingEntityUsers? toRenderingOrOrdering = NotificationToRenderingOrOrderingEntityUsers.ToAll)
        {
            var validEmails = new List<string>();

            var availableEntityUsersData = new List<EntityUserForNotificationDto>();

            if (toRenderingOrOrdering == NotificationToRenderingOrOrderingEntityUsers.ToOrdering)
            {
                var orderData = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => new { o.AssignedProviderId, o.OrderType });
                availableEntityUsersData = await _teamsService.GetEntityUsersForOrder(practiceId, orderData.AssignedProviderId, orderData.OrderType);
            }
            else
            {
                availableEntityUsersData = await _entityUserUnitOfWorks.GetSelectedColumnsByConditionToListAsync(
                    eu => eu.EntityId == practiceId
                        && eu.IsCertified
                        && eu.IsEnabled
                        && eu.ApplicationUser.EmailConfirmed,
                        eu => new EntityUserForNotificationDto
                        {
                            Id = eu.Id,
                            PhoneNumber = eu.ApplicationUser.PhoneNumber,
                            ApplicationUserId = eu.ApplicationUserId,
                            Email = eu.ApplicationUser.Email,
                            EntityId = practiceId
                        }
                    );
                
            }

            foreach (var availableEntityUserData in availableEntityUsersData)
            {
                // Get the role of the entity user
                var roleId = await _context.UserRoles
                    .Where(ur => ur.UserId == availableEntityUserData.ApplicationUserId && ur.EntityId == practiceId)
                    .Select(ur => ur.RoleId)
                    .FirstOrDefaultAsync();

                var roleName = string.Empty;
                var role = await _roleManager.FindByIdAsync(roleId);
                roleName = role?.Name ?? string.Empty;

                // Skip Email sending if the user is "OrderingOnlyStaff" and toRenderingOrOrdering is "ToRendering"
                if (roleName == Roles.OrderingOnlyStaff.ToString() && toRenderingOrOrdering == NotificationToRenderingOrOrderingEntityUsers.ToRendering)
                {
                    continue;
                }

                // Check if Email notifications are enabled for the entity user
                var isEmailEnabled = await _entityUserNotificationsUnitOfWork.IsEmailEnabled(availableEntityUserData.Id, notificationReason);

                if (isEmailEnabled)
                {
                    validEmails.Add(availableEntityUserData.Email);
                }
            }

            // Check if there are valid emails to send
            if (validEmails.Any())
            {
                var message = new EmailSender(
                    validEmails,
                    emailSubject,
                    emailContent,
                    nameOf
                );

                var toType = toRenderingOrOrdering switch
                {
                    NotificationToRenderingOrOrderingEntityUsers.ToOrdering => ToType.OrderingPracticeStaff,
                    NotificationToRenderingOrOrderingEntityUsers.ToRendering => ToType.RenderingPracticeStaff,
                    _ => ToType.PracticeStaff
                };

                await _emailService.SendEmail(message, toType);
            }
        }

        public async Task SendSMSNotificationToPracticeStaff(
            Guid practiceId,
            Guid orderId,
            NotificationReason notificationReason,
            string SMSContent,
            NotificationToRenderingOrOrderingEntityUsers? toRenderingOrOrdering = NotificationToRenderingOrOrderingEntityUsers.ToAll)
        {
            // Check Twilio service status
            var checkTwilio = await _twilioSmsService.CheckTwilioServiceStatus();
            if (checkTwilio.Status == "true")
            {
                var validPhoneNumbers = new List<string>();

                var availableEntityUsersData = new List<EntityUserForNotificationDto>();

                if (toRenderingOrOrdering == NotificationToRenderingOrOrderingEntityUsers.ToOrdering)
                {
                    var orderData = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => new { o.AssignedProviderId, o.OrderType });
                    availableEntityUsersData = await _teamsService.GetEntityUsersForOrder(practiceId, orderData.AssignedProviderId, orderData.OrderType);
                }
                else
                {
                    availableEntityUsersData = await _entityUserUnitOfWorks.GetSelectedColumnsByConditionToListAsync(
                        eu => eu.EntityId == practiceId
                            && eu.IsCertified
                            && eu.IsEnabled
                            && eu.ApplicationUser.PhoneNumberConfirmed
                            && eu.ApplicationUser.TwilioOptedIn,
                            eu => new EntityUserForNotificationDto
                            {
                                Id = eu.Id,
                                PhoneNumber = eu.ApplicationUser.PhoneNumber,
                                ApplicationUserId = eu.ApplicationUserId,
                                Email = eu.ApplicationUser.Email,
                                EntityId = practiceId
                            }
                        );
                }

                foreach (var availableEntityUserData in availableEntityUsersData)
                {
                    // Get the role of the entity user
                    var roleId = await _context.UserRoles
                        .Where(ur => ur.UserId == availableEntityUserData.ApplicationUserId && ur.EntityId == practiceId)
                        .Select(ur => ur.RoleId)
                        .FirstOrDefaultAsync();

                    var roleName = string.Empty;
                    var role = await _roleManager.FindByIdAsync(roleId);
                    roleName = role?.Name ?? string.Empty;

                    // Skip SMS sending if the user is "OrderingOnlyStaff" and toRenderingOrOrdering is "ToRendering"
                    if (roleName == Roles.OrderingOnlyStaff.ToString() && toRenderingOrOrdering == NotificationToRenderingOrOrderingEntityUsers.ToRendering)
                    {
                        continue;
                    }

                    // Check if SMS notifications are enabled for the entity user
                    var isSMSEnabled = await _entityUserNotificationsUnitOfWork.IsSMSEnabled(availableEntityUserData.Id, notificationReason);

                    if (isSMSEnabled)
                    {
                        // Send SMS to the user's phone number
                        var smsData = new SmsData { ToPhoneNumber = availableEntityUserData.PhoneNumber };
                        var smsResult = await _twilioSmsService.SendSms(smsData, SMSContent, SmsReceiver.User);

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

                            var notificationAuditLogDto = new NotificationAuditLogForCreateDto
                            {
                                FromName = ResponseMessages.System,
                                FromEmailOrPhoneNumber = _twilioSmsService.GetTwilioPhoneNumber(),
                                ToType = toRenderingOrOrdering switch
                                {
                                    NotificationToRenderingOrOrderingEntityUsers.ToOrdering => ToType.OrderingPracticeStaff,
                                    NotificationToRenderingOrOrderingEntityUsers.ToRendering => ToType.RenderingPracticeStaff,
                                    _ => ToType.PracticeStaff
                                },
                                NotificationsType = NotificationsTypes.SMS,
                                Status = finalStatus,
                                TwilioSmsSid = sid,
                                TransmissionError = errorMessage,
                                MessageTitle = notificationReason.ToString(),
                                MessageContents = SMSContent,
                                ToEmailsOrPhoneNumber = new List<NotificationAuditLogRecipientEmailOrPhoneNumberDto>
                                {
                                    new NotificationAuditLogRecipientEmailOrPhoneNumberDto
                                    {
                                        EmailOrPhoneNumber = availableEntityUserData.PhoneNumber
                                    }
                                }
                            };

                            await _notificationAuditLogUnitOfWork.LogNotificationAsync(notificationAuditLogDto);
                        }

                    }
                }
            }
        }
    }
}