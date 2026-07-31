/// <summary>
/// Data transfer object (DTO) for Reading an Taxonomy record.
/// </summary>
public record TaxonomiesForReadDto : TreeableDto<TaxonomiesForReadDto>
{
    /// <summary>
    /// Gets or sets the code associated with the taxonomy (nullable).
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// Gets or sets the display name of the taxonomy (nullable).
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// Gets or sets the description of the taxonomy (nullable).
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the weight of the taxonomy.
    /// </summary>
    public int Weight { get; set; }
}