/// <summary>
/// Data transfer object (DTO) for updating an Invitation record.
/// </summary>
public record InvitationsForUpdateDto : BaseDto
{
    /// <summary>
    /// Gets or sets a value indicating whether the invitation is approved or not.
    /// </summary>
    public bool IsApproved { get; set; }

    /// <summary>
    /// Gets or sets the status of the invitation.
    /// </summary>
    public Status Status { get; set; }

    /// <summary>
    /// Gets or sets the name of the user who approved the invitation (nullable).
    /// </summary>
    public string? ApprovedBy { get; set; }

    /// <summary>
    /// Gets or sets the name of the user who denied the invitation (nullable).
    /// </summary>
    public string? DeniedBy { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the invitation was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}