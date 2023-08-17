namespace MedExchange.Common.Entities
{
    public class EntityUserNotifications : BaseEntity
    {
        public bool IsSMSEnabled { get; set; }
        public bool IsEmailEnabled { get; set; }
        public Guid NotificationId { get; set; }
        public Notifications Notifications { get; set; }
        public Guid EntityUserId { get; set; }
        public EntityUsers EntityUsers { get; set; }
    }
}