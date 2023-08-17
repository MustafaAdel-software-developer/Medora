namespace MedExchange.Common.Entities
{
    public class EntityUserPreferences : BaseEntity
    {
        public string Key { get; set; }
        public string? Value { get; set; }
        public Guid EntityUserId { get; set; }
        public EntityUsers EntityUser { get; set; }
    }
}