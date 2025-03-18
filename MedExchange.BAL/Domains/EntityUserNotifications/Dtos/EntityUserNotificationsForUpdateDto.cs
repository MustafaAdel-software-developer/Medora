public record EntityUserNotificationsForUpdateDto : BaseDto
{
    public List<NotificationsForUpdateDto> Notifications { get; set; }
}