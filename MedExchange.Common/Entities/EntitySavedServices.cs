namespace MedExchange.Common.Entities
{
    public class EntitySavedServices : BaseEntity
    {
        public Guid EntityId { get; set; }
        public Guid ServiceId { get; set; }
        public Entity Entity { get; set; }
        public Services Service { get; set; }
    }
}