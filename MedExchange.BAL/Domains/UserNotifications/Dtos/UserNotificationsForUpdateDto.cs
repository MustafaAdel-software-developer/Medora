public record UserNotificationsForUpdateDto : BaseDto
{
    public List<NotificationsForUpdateDto> Notifications { get; set; }
}