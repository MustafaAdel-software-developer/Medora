/// <summary>
/// Represents a Data Transfer Object (DTO) for assigning taxonomies with read permissions.
/// </summary>
public record AssignTaxonomiesForReadDto : BaseDto
{
    /// <summary>
    /// Gets or sets a Id of the Assign Taxonomy.
    /// </summary>
    public Guid Id { get; set; }
    /// <summary>
    /// Gets or sets a value indicating whether the taxonomy is primary.
    /// </summary>
    public bool IsPrimary { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the taxonomy.
    /// </summary>
    public int TaxonomyId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier associated with this assignment.
    /// </summary>
    public Guid IdentifierId { get; set; }
    public string? Label { get; set; }
    public string? Code { get; set; }
    public string? Description { get; set; }
}