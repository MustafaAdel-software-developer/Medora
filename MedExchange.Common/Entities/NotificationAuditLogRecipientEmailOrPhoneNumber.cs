namespace MedExchange.Common.Entities
{
    public class NotificationAuditLogRecipientEmailOrPhoneNumber : BaseEntity
    {
        public string? EmailOrPhoneNumber { get; set; }
        public Guid NotificationAuditLogId { get; set; }
        public NotificationAuditLog NotificationAuditLog { get; set; }

    }
}