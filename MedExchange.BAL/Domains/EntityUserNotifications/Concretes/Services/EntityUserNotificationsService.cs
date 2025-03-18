namespace MedExchange.BAL.Domains.NPI.Concretes.Services
{
    public class EntityUserNotificationsService : IEntityUserNotificationsService
    {
        private readonly INotificationsUnitOfWork _notificationsUnitOfWork;
        private readonly IEntityUserNotificationsUnitOfWork _entityUserNotificationsUnitOfWork;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IGenericService _genericService;
        private readonly INotificationsService _notificationsService;

        public EntityUserNotificationsService(INotificationsUnitOfWork notificationsUnitOfWork, IEntityUserNotificationsUnitOfWork entityUserNotificationsUnitOfWork, ICurrentUser currentUser, IEntityUserUnitOfWorks entityUserUnitOfWork, IGenericService genericService, INotificationsService notificationsService)
        {
            _notificationsUnitOfWork = notificationsUnitOfWork;
            _entityUserNotificationsUnitOfWork = entityUserNotificationsUnitOfWork;
            _currentUser = currentUser;
            _entityUserUnitOfWork = entityUserUnitOfWork;
            _genericService = genericService;
            _notificationsService = notificationsService;
        }

        public async Task CreateOwnerNotifications(Guid entityUserId)
        {
            var getOwnerNotifications = await _notificationsUnitOfWork
                 .ReadRecordsByExpressionAsync(n => n.Type == NotificationType.PerOwner);
            var entityType = await
                _entityUserUnitOfWork
                .GetSelectedColumnsByCondition(eu => eu.Id == entityUserId && eu.IsOwner,
                eu => eu.Entity.EntityType);
            if (getOwnerNotifications.Count > 0)
            {
                var entityUserNotifications = new List<EntityUserNotifications>();
                var userOptIn = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(eu => eu.Id == entityUserId, eu => eu.ApplicationUser.ReceiveSmsMessages);

                foreach (var notify in getOwnerNotifications)
                {
                    if (entityType == EntityType.Individual && (notify.Reason == NotificationReason.PracticeDeclined || notify.Reason == NotificationReason.PracticeVerified))
                        continue;
                    else
                    {
                        var entityUserNotification = new EntityUserNotifications
                        {
                            EntityUserId = entityUserId,
                            Notifications = notify,
                        };
                        if (notify.HasSMS)
                            entityUserNotification.IsSMSEnabled = userOptIn;
                        entityUserNotifications.Add(entityUserNotification);
                    }
                }
                await _entityUserNotificationsUnitOfWork
                    .AddRangeAsync(entityUserNotifications);
            }
        }

        public async Task CreateProviderNotificationsInPractice(Guid entityUserId)
        {
            var getProviderNotificationsPerPractice = await _notificationsUnitOfWork
                .ReadRecordsByExpressionAsync(n => n.Type == NotificationType.PerProviderInPractice);
            if (getProviderNotificationsPerPractice.Count > 0)
            {
                var entityUserNotifications = new List<EntityUserNotifications>();
                var userOptIn = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(eu => eu.Id == entityUserId, eu => eu.ApplicationUser.ReceiveSmsMessages);
                foreach (var notify in getProviderNotificationsPerPractice)
                {
                    var entityUserNotification = new EntityUserNotifications
                    {
                        EntityUserId = entityUserId,
                        Notifications = notify,
                    };
                    if (notify.HasSMS)
                        entityUserNotification.IsSMSEnabled = userOptIn;
                    entityUserNotifications.Add(entityUserNotification);
                }
                await _entityUserNotificationsUnitOfWork
                    .AddRangeAsync(entityUserNotifications);
            }
        }

        public async Task CreateUserNotificationsInPractice(Guid entityUserId)
        {
            var getUserNotificationsPerPractice = await _notificationsUnitOfWork
                .ReadRecordsByExpressionAsync(n => n.Type == NotificationType.PerUserInPractice);
            if (getUserNotificationsPerPractice.Count > 0)
            {
                var entityUserNotifications = new List<EntityUserNotifications>();
                var userOptIn = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(eu => eu.Id == entityUserId, eu => eu.ApplicationUser.ReceiveSmsMessages);

                foreach (var notify in getUserNotificationsPerPractice)
                {
                    var entityUserNotification = new EntityUserNotifications
                    {
                        EntityUserId = entityUserId,
                        Notifications = notify,
                    };
                    if (notify.HasSMS)
                        entityUserNotification.IsSMSEnabled = userOptIn;
                    entityUserNotifications.Add(entityUserNotification);
                }
                await _entityUserNotificationsUnitOfWork
                    .AddRangeAsync(entityUserNotifications);
            }
        }

        public async Task<OneOf<NotificationsForReadDto, Response>> GetEntityUserNotification(Guid? entityUserId)
        {
            var validationResponse = await
               ValidateEntityUserNotificationsAsync(entityUserId);
            if (validationResponse.IsT1)
                return validationResponse.AsT1;
            entityUserId = validationResponse.AsT0;
            var entityUserNotification = await
                _entityUserNotificationsUnitOfWork
                .ReadRecordsByExpressionAsync(eun => eun.EntityUserId == entityUserId);

            var tokenRole = _currentUser.GetUserEntityRole();

            var notificationsDto = new List<NotificationForReadDto>();

            if (entityUserNotification.Count > 0)
            {
                foreach (var userNotification in entityUserNotification)
                {
                    var notifyData = await _notificationsUnitOfWork
                        .GetSelectedColumnsByCondition(n => n.Id == userNotification.NotificationId, n => new NotificationForReadDto
                        {
                            HasSMS = n.HasSMS,
                            IsHighPriority = n.IsHighPriority,
                            Key = n.Reason,
                            Id = n.Id,
                        });
                    var values = new NotificationValues();
                    values.IsEmailEnabled = userNotification.IsEmailEnabled;
                    values.IsSMSEnabled = userNotification.IsSMSEnabled;
                    notifyData.Values = values;

                    if (tokenRole == Roles.OrderingOnlyStaff.ToString())
                    {
                        if (notifyData.Key == NotificationReason.OrderCancellation ||
                            notifyData.Key == NotificationReason.ScheduledOrders ||
                            notifyData.Key == NotificationReason.AssignNewOrders)
                        {
                            notificationsDto.Add(notifyData);
                        }

                        continue;
                    }

                    notificationsDto.Add(notifyData);
                }
            }
            var sortedNotification = notificationsDto
               .OrderBy(n => n.Key)
               .ToList();

            var applicationUser = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(
                eu => eu.Id == entityUserId,
                eu => new
                {
                    IsOptedOut = !eu.ApplicationUser.ReceiveSmsMessages,
                    IsPhoneNumberVerified = eu.ApplicationUser.PhoneNumberConfirmed
                }
            );

            return new NotificationsForReadDto
            {
                Notifications = sortedNotification,
                IsOptedOut = applicationUser.IsOptedOut,
                IsPhoneNumberVerified = applicationUser.IsPhoneNumberVerified
            };
        }

        public async Task<Response> UpdateEntityUserNotification(Guid? entityUserId, EntityUserNotificationsForUpdateDto dto)
        {
            var validationResponse = await
               ValidateEntityUserNotificationsAsync(entityUserId);
            if (validationResponse.IsT1)
                return validationResponse.AsT1;
            entityUserId = validationResponse.AsT0;
            var entityUserNotifications = new List<EntityUserNotifications>();
            foreach (var notify in dto.Notifications)
            {
                var notification = await _notificationsUnitOfWork.ReadByIdAsync(notify.Id);
                var IsUserOptedOut = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(eu => eu.Id == entityUserId, eu => !eu.ApplicationUser.ReceiveSmsMessages);
                if (notification is Notifications)
                {
                    var responseResult = await _notificationsService
                        .HandleNotificationResponseAsync(notification, notify);
                    if (responseResult is Response)
                        return responseResult;
                    var entityUserNotification = await _entityUserNotificationsUnitOfWork
                    .ReadRecordByExpressionAsync(eun => eun.EntityUserId == entityUserId
                    && eun.NotificationId == notify.Id);
                    if (entityUserNotification is EntityUserNotifications)
                    {
                        if (IsUserOptedOut && notify.Values.IsSMSEnabled)
                            return await _genericService.CreateResponse(ResponseMessages.Error,ResponseMessages.UserIsOptedOutCantChangeEmail);
                        else
                        {
                            entityUserNotification.IsEmailEnabled = notify.Values.IsEmailEnabled;
                            entityUserNotification.IsSMSEnabled = notify.Values.IsSMSEnabled;
                            entityUserNotifications.Add(entityUserNotification);
                        }
                    }
                    else
                    {
                        return await _genericService
                         .CreateResponse(ResponseMessages.Error,
                         ResponseMessages.NotFound(ResponseMessages.UserNotification));
                    }
                }
            }
            await _entityUserNotificationsUnitOfWork
                .UpdateRangeAsync(entityUserNotifications);
            return await _genericService
                .CreateResponse(ResponseMessages.Success,
                ResponseMessages.Updated(ResponseMessages.UserNotification));
        }

        private async Task<OneOf<Guid, Response>> ValidateEntityUserNotificationsAsync(Guid? entityUserId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());

            if (entityUserId == Guid.Empty)
            {
                var userId = _currentUser.GetUserId();
                entityUserId = await _entityUserUnitOfWork
                    .GetSelectedColumnsByCondition(
                    eu => eu.ApplicationUserId == userId && eu.EntityId == tokenEntityId && eu.IsEnabled,
                    eu => eu.Id);
            }
            else
            {
                var tokenRole = _currentUser.GetUserEntityRole();
                if (!await _entityUserUnitOfWork
                                .IsRecordExistByExpressionAsync(
                                eu => eu.Id == entityUserId && eu.EntityId == tokenEntityId) || tokenRole != Roles.Admin.ToString())
                {
                    return await _genericService.CreateResponse(ResponseMessages.Forbidden, ResponseMessages.Forbidden);
                }
            }
            var result = await _genericService.CheckRecordExist(
                _entityUserUnitOfWork,
                eu => eu.Id == entityUserId,
                ResponseMessages.NotFound(ResponseMessages.User),
                false);

            if (result is Response)
                return result;

            return (Guid)entityUserId;
        }
    }
}