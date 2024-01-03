/// <summary>
/// Represents a Data Transfer Object (DTO) for creating an entity user.
/// </summary>
public record EntityUserForCreateDto : BaseDto
{
    /// <summary>
    /// Gets or sets a value indicating whether the user is approved within the entity.
    /// </summary>
    public bool IsApproved { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the entity to which the user belongs.
    /// </summary>
    public Guid EntityId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the application user associated with the entity user.
    /// </summary>
    public string ApplicationUserId { get; set; }
}