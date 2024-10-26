/// <summary>
/// Data transfer object for updating notification status.
/// </summary>
public record BellNotificationsForUpdateDto : BaseDto
{
    /// <summary>
    /// Gets or sets a value indicating whether the notification has been read.
    /// </summary>
    public bool IsRead { get; set; } = true;
}

