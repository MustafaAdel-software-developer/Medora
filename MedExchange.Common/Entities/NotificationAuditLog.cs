namespace MedExchange.Common.Entities
{
    public class NotificationAuditLog : BaseEntity
    {
        public string FromName { get; set; }
        public string? FromEmailOrPhoneNumber { get; set; }
        public ToType ToType { get; set; }
        public string ToName { get; set; }
        public ICollection<NotificationAuditLogRecipientEmailOrPhoneNumber>? ToEmailsOrPhoneNumber { get; set; }
        public NotificationsTypes NotificationsType { get; set; }
        public TransmissionStatus Status { get; set; }
        public string? TransmissionError { get; set; }
        public string MessageTitle { get; set; }
        public string MessageContents { get; set; }
        public string? TwilioSmsSid { get; set; }
    }
}