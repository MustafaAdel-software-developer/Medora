namespace MedExchange.BAL.Domains.EntityFavouritePractice.Dtos;
/// <summary>
/// Data transfer object for creating a favorite practice for an entity.
/// </summary>
public record EntityFavouritePracticeForCreateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the ID of the entity.
    /// </summary>
    public Guid EntityId { get; set; }

    /// <summary>
    /// Gets or sets the ID of the favorite practice.
    /// </summary>
    public Guid FavouritePracticeId { get; set; }
}
