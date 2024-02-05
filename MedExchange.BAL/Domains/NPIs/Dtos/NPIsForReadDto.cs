public record NPIsForReadDto : BaseDto
{
    /// <summary>
    /// Gets or sets the npi id associated with the record.
    /// </summary>
    public Guid Id { get; set; }
    /// <summary>
    /// Gets or sets the NPI number associated with the record.
    /// </summary>
    public string NpiNumber { get; set; }
    /// <summary>
    /// Gets or sets the identifier id associated with the record.
    /// </summary>
    public Guid IdentifierId { get; set; }
}