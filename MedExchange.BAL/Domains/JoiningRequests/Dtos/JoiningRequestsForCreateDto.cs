/// <summary>
/// Data transfer object (DTO) for creating a JoiningRequest.
/// </summary>
public record JoiningRequestsForCreateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the unique identifier of the application user making the joining request.
    /// </summary>
    public string ApplicationUserId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the entity to which the joining request is made.
    /// </summary>
    public Guid EntityId { get; set; }
    [JsonIgnore]
    public Status Status { get; set; } = Status.Pending;
    [JsonIgnore]
    public DateTime? RequestDate { get; set; } = DateTime.UtcNow;
}