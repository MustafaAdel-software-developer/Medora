/// <summary>
/// Data transfer object (DTO) for Reading an Diagnosis record.
/// </summary>
public record DiagnosisForReadDto : TreeableDto<DiagnosisForReadDto>
{
    /// <summary>
    /// Gets or sets the Name associated with the Diagnosis (nullable).
    /// </summary>
    [JsonPropertyName("Code")]
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the description of the Diagnosis (nullable).
    /// </summary>
    ///
    [JsonPropertyName("label")]
    public string? Description { get; set; }
    public int Count { get; set; }
}