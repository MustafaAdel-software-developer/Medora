public record NPIsForUpdateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the NPI number associated with the record.
    /// </summary>
    public string NpiNumber { get; set; }
}