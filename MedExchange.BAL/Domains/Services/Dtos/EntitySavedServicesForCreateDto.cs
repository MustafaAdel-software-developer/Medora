namespace MedExchange.BAL.Domains.Service.Dtos;
/// <summary>
/// Data transfer object for creating a saved service for an entity.
/// </summary>
public record EntitySavedServicesForCreateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the ID of the entity.
    /// </summary>
    public Guid EntityId { get; set; }

    /// <summary>
    /// Gets or sets the ID of the service to be saved.
    /// </summary>
    public Guid ServiceId { get; set; }
}
