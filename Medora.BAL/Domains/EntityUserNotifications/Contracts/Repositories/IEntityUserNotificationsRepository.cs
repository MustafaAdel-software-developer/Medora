public interface IEntityUserNotificationsRepository : IBaseRepository<EntityUserNotifications>
{
    Task<bool> IsEmailEnabled(Guid entityUserId , NotificationReason notificationReason);
    Task<bool> IsSMSEnabled(Guid entityUserId , NotificationReason notificationReason);
}