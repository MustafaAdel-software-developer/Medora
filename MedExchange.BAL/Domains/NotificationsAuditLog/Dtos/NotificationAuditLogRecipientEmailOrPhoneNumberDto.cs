namespace MedExchange.BAL.Domains.NotificationsAuditLog.Dtos
{
    public record NotificationAuditLogRecipientEmailOrPhoneNumberDto : BaseDto
    {
        public string EmailOrPhoneNumber { get; set; }
    }
}
