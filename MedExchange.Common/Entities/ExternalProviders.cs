namespace MedExchange.Common.Entities
{
    public class ExternalProviders: BaseEntity
    {
        public string NPI { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }
    }
}
