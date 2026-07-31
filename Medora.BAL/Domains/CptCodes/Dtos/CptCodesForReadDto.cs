/// <summary>
/// Represents a CPT (Current Procedural Terminology) code for reading purposes.
/// </summary>
public record CptCodesForReadDto : BaseDto
{
    /// <summary>
    /// Gets or sets the unique identifier of the CPT code.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the CPT code.
    /// </summary>
    public string CPTCode { get; set; }

    /// <summary>
    /// Gets or sets the critical modifier of the CPT code.
    /// </summary>
    public string? CriticalMod { get; set; }

    /// <summary>
    /// Gets or sets the friendly full description of the CPT code.
    /// </summary>
    public string FriendlyFull { get; set; }

    /// <summary>
    /// Gets or sets the friendly short description of the CPT code.
    /// </summary>
    public string FriendlyShort { get; set; }

    /// <summary>
    /// Gets or sets the description of the CPT code.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets the count of the CPT code with filters.
    /// </summary>
    public int Count { get; set; }
}
