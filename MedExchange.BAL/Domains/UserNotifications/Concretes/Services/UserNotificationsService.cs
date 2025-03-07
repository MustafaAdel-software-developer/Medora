namespace MedExchange.BAL.Domains.NPI.Concretes.Services
{
    public class UserNotificationsService : IUserNotificationsService
    {
        private readonly IUserNotificationsUnitOfWork _userNotificationsUnitOfWork;
        private readonly INotificationsUnitOfWork _notificationsUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly ICurrentUser _currentUser;
        private readonly INotificationsService _notificationsService;
        private readonly UserManager<ApplicationUser> _userManager;
        public UserNotificationsService(IUserNotificationsUnitOfWork userNotificationsUnitOfWork, INotificationsUnitOfWork notificationsUnitOfWork, IGenericService genericService, ICurrentUser currentUser, INotificationsService notificationsService, UserManager<ApplicationUser> userManager)
        {
            _userNotificationsUnitOfWork = userNotificationsUnitOfWork;
            _notificationsUnitOfWork = notificationsUnitOfWork;
            _genericService = genericService;
            _currentUser = currentUser;
            _notificationsService = notificationsService;
            _userManager = userManager;
        }

        public async Task CreateProviderNotifications(string userId)
        {
            var getNotificationsPerProvider = await _notificationsUnitOfWork
                .ReadRecordsByExpressionAsync(n => n.Type == NotificationType.PerProvider);
            if (getNotificationsPerProvider.Count > 0)
            {
                var userNotifications = new List<UserNotifications>();
                var userOptIn = await _userManager.Users.Where(u => u.Id == userId).Select(u => u.ReceiveSmsMessages).FirstOrDefaultAsync();

                foreach (var notify in getNotificationsPerProvider)
                {
                    var userNotification = new UserNotifications
                    {
                        ApplicationUserId = userId,
                        Notifications = notify,
                    };
                    if (notify.HasSMS)
                        userNotification.IsSMSEnabled = userOptIn;
                    userNotifications.Add(userNotification);
                }
                await _userNotificationsUnitOfWork
                    .AddRangeAsync(userNotifications);
            }
        }

        public async Task<OneOf<NotificationsForReadDto,Response>> GetUserNotification(bool isAdmin)
        {
            var userFromToken = _currentUser.GetUserId();
            var checkUserExist = await _genericService
                .CheckUserExistsById(userFromToken);
            if (checkUserExist is Response)
                return checkUserExist;
            var userNotifications = await
                _userNotificationsUnitOfWork
                .ReadRecordsByExpressionAsync(un => un.ApplicationUserId == userFromToken && un .IsAdmin == isAdmin );

            var notificationsDto = new List<NotificationForReadDto>();
            if (userNotifications.Count > 0)
            {
                foreach (var userNotification in userNotifications)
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
                    notificationsDto.Add(notifyData);
                }
            }
            var sortedNotification = notificationsDto
                .OrderBy(n => n.Key)
                .ToList();

            var applicationUser = await _userManager.Users
                .Where(u => u.Id == userFromToken)
                .Select(u => new
                {
                    IsOptedOut = !u.ReceiveSmsMessages,
                    IsPhoneNumberVerified = u.PhoneNumberConfirmed
                })
                .FirstOrDefaultAsync();

            return new NotificationsForReadDto
            {
                Notifications = sortedNotification,
                IsOptedOut = applicationUser.IsOptedOut,
                IsPhoneNumberVerified = applicationUser.IsPhoneNumberVerified
            };
        }

        public async Task<Response> UpdateUserNotification(UserNotificationsForUpdateDto dto)
        {
            var tokenUserId = _currentUser.GetUserId();
            var userNotifications = new List<UserNotifications>();
            foreach (var notify in dto.Notifications)
            {
                var notification = 
                            await _notificationsUnitOfWork
                                  .ReadByIdAsync(notify.Id);
                if (notification is Notifications)
                {
                    var responseResult = await _notificationsService
                        .HandleNotificationResponseAsync(notification,notify);
                    if (responseResult is Response)
                        return responseResult;
                    var userNotification = await _userNotificationsUnitOfWork
                    .ReadRecordByExpressionAsync(un => un.ApplicationUserId == tokenUserId
                    && un.NotificationId == notify.Id);
                    var IsUserOptedOut = await _userManager.Users.Where(u => u.Id == tokenUserId).Select(u => !u.ReceiveSmsMessages).FirstOrDefaultAsync();
                    if (userNotification is UserNotifications)
                    {
                        if (IsUserOptedOut && notify.Values.IsSMSEnabled)
                            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserIsOptedOutCantChangeEmail);
                        userNotification.IsEmailEnabled = notify.Values.IsEmailEnabled;
                        userNotification.IsSMSEnabled = notify.Values.IsSMSEnabled;
                        userNotifications.Add(userNotification);
                    }
                    else
                    {
                        return await _genericService
                         .CreateResponse(ResponseMessages.Error,
                         ResponseMessages.NotFound(ResponseMessages.UserNotification));
                    }
                }
            }
            await _userNotificationsUnitOfWork
                .UpdateRangeAsync(userNotifications);
            return await _genericService
                .CreateResponse(ResponseMessages.Success,
                ResponseMessages.Updated(ResponseMessages.UserNotification));
        }
    }
}