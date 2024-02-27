/// <summary>
/// Data transfer object (DTO) for updating an Joining Request record.
/// </summary>
public record JoiningRequestsForUpdateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the updated status of the joining request.
    /// </summary>
    public Status Status { get; set; }
    /// <summary>
    /// Gets or sets the role of the joining request.
    /// </summary>
    public Roles? Role { get; set; }
}