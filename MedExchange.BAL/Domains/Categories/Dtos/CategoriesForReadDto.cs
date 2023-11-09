namespace MedExchange.BAL.Domains.Categories.Dtos;

/// <summary>
/// Data transfer object (DTO) for Reading an Categories record.
/// </summary>
public record CategoriesForReadDto : TreeableDto<CategoriesForReadDto>
{
    /// <summary>
    /// Gets or sets the Name associated with the Categories (nullable).
    /// </summary>
    [JsonPropertyName("label")]
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the description of the Categories (nullable).
    /// </summary>
    ///
    public string? Description { get; set; }
    /// <summary>
    /// Gets or sets IsSelectable of the Categories
    /// </summary>
    ///
    public bool IsSelectable { get; set; }
}