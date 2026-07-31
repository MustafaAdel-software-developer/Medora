/// <summary>
/// Data transfer object (DTO) for Reading an State record.
/// </summary>
public record StatesForReadDto : BaseDto
{
    /// <summary>
    /// Gets or sets the unique identifier of the state.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the state.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the short name or abbreviation of the state.
    /// </summary>
    public string StateShortName { get; set; }
}