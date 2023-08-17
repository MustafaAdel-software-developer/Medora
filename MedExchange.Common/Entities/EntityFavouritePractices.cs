namespace MedExchange.Common.Entities
{
    public class EntityFavouritePractices : BaseEntity
    {
        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }
        public Guid FavouritePracticeId { get; set; }
        public Entity FavouritePractice { get; set; }
    }
}