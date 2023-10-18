/// <summary>
/// Represents a Data Transfer Object (DTO) for creating assignments of taxonomies.
/// </summary>
public record AssignTaxonomiesForCreateDto : BaseDto
{
    /// <summary>
    /// Gets or sets a value indicating whether the taxonomy assignment is primary.
    /// </summary>
    public bool IsPrimary { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the taxonomy to be assigned.
    /// </summary>
    public int TaxonomyId { get; set; }
}