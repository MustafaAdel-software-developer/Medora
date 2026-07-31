/// <summary>
/// Represents a Data Transfer Object (DTO) for updating entity user information.
/// </summary>
public record EntityUserForUpdateDto : BaseDto
{
    /// <summary>
    /// Gets or sets a value indicating whether the entity user is enabled.
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the entity user is certified.
    /// </summary>
    public bool IsCertified { get; set; }

    /// <summary>
    /// Gets or sets the date when the entity user was last certified.
    /// </summary>
    public DateTime? LastCertifiedDate { get; set; }
}