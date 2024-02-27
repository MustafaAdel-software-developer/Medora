/// <summary>
/// Data transfer object (DTO) for Reading an Joining Request record.
/// </summary>
public record JoiningRequestsForReadDto : BaseDto
{
    /// <summary>
    /// Gets or sets the unique identifier of the joining request.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the entity to which the joining request is made.
    /// </summary>
    public Guid EntityId { get; set; }
    /// <summary>
    /// Gets or sets the unique identifier of the entity to which the joining request is made.
    /// </summary>
    public string EntityName { get; set; }

    /// <summary>
    /// Gets or sets the optional name of the technical support contact for the entity.
    /// </summary>
    public string? TechnicalSupportName { get; set; }

    /// <summary>
    /// Gets or sets the phone number for technical support.
    /// </summary>
    public string TechnicalSupportPhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the email address for technical support.
    /// </summary>
    public string TechnicalSupportEmail { get; set; }
    /// <summary>
    /// Gets or sets the unique identifier of the application user who made the joining request.
    /// </summary>
    public string ApplicationUserId { get; set; }

    /// <summary>
    /// Gets or sets the status of the joining request.
    /// </summary>
    public Status Status { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the joining request is approved or not.
    /// </summary>
    public bool IsApproved { get; set; }
}