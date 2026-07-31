/// <summary>
/// Represents a Data Transfer Object (DTO) for creating National Provider Identifier (NPI) records.
/// </summary>
public record NPIsForCreateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the NPI number associated with the record.
    /// </summary>
    public string NpiNumber { get; set; }
}