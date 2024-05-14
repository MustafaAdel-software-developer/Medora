/// <summary>
/// Data transfer object for updating a service.
/// </summary>
public record ServicesForUpdateDto : BaseDto
{
    /// <summary>
    /// Gets or sets a value indicating whether the service is published.
    /// </summary>
    public bool IsPublished { get; set; }
}
