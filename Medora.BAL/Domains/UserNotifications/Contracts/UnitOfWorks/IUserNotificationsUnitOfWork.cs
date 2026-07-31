public interface IUserNotificationsUnitOfWork : IBaseUnitOfWork<UserNotifications>
{
    Task<bool> IsEmailEnabled(string userId, NotificationReason notificationReason);
    Task<bool> IsSMSEnabled(string userId, NotificationReason notificationReason);
}