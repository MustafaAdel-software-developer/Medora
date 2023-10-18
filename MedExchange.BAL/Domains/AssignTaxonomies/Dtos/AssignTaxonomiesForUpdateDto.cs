public record AssignTaxonomiesForUpdateDto : BaseDto
{
    /// <summary>
    /// Gets or sets a value indicating whether the taxonomy is primary.
    /// </summary>
    public bool IsPrimary { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the taxonomy.
    /// </summary>
    public int TaxonomyId { get; set; }
}