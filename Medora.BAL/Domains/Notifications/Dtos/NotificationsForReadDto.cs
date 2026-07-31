public record NotificationsForReadDto : BaseDto
{
    public List<NotificationForReadDto> Notifications { get; set; }
    public bool IsOptedOut { get; set; }
    public bool IsPhoneNumberVerified { get; set; }
}
