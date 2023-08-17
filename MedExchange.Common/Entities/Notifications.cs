namespace MedExchange.Common.Entities
{
    public class Notifications : BaseEntity
    {
        public Notifications()
        {
            EntityUserNotifications = new HashSet<EntityUserNotifications>();
            UserNotifications = new HashSet<UserNotifications>();
        }

        public NotificationReason Reason { get; set; }
        public NotificationType Type { get; set; }
        public bool HasSMS { get; set; }
        public bool HasEmail { get; set; }
        public bool IsHighPriority { get; set; }
        public ICollection<EntityUserNotifications> EntityUserNotifications { get; set; }
        public ICollection<UserNotifications> UserNotifications { get; set; }
    }
}