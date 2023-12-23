namespace MedExchange.BAL.Domains.Entities.Dtos;
/// <summary>
/// Data transfer object for updating entity-specific orders settings.
/// </summary>
public record EntityOrdersSettingsDto : BaseDto
{
    /// <summary>
    /// Gets or sets the maximum allowed orders quantity for the entity.
    /// </summary>
    public int MaxOrdersQuantity { get; set; }
}

