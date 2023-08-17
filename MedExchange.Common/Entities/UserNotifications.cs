namespace MedExchange.Common.Entities
{
    public class UserNotifications : BaseEntity
    {
        public bool IsSMSEnabled { get; set; }
        public bool IsEmailEnabled { get; set; }
        public Guid NotificationId { get; set; }
        public Notifications Notifications { get; set; }
        public string ApplicationUserId { get; set; }
        public bool IsAdmin { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
    }
}
