public record NotificationsForUpdateDto : BaseDto
{
    public Guid Id { get; set; }
    public NotificationReason Key { get; set; }
    public bool IsHighPriority { get; set; }
    public bool HasSMS { get; set; }
    public NotificationValues Values { get; set; }
}