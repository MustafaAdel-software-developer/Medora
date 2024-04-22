namespace MedExchange.BAL.Domains.EntityFavouritePractice.Dtos;
public record EntityFavouritePracticeForReadDto : BaseDto
{
    public Guid Id { get; set; }
    public Guid EntityId { get; set; }
    public Guid FavouritePracticeId { get; set; }
}