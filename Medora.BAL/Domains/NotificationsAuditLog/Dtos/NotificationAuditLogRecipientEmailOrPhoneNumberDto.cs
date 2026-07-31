namespace Medora.BAL.Domains.NotificationsAuditLog.Dtos
{
    public record NotificationAuditLogRecipientEmailOrPhoneNumberDto : BaseDto
    {
        public string EmailOrPhoneNumber { get; set; }
    }
}
