namespace MedExchange.Common.Entities
{
    public class Locations : BaseEntity
    {
        public Locations()
        {
            ServiceLocations = new HashSet<ServiceLocations>();
            OrderRenderedLocations = new HashSet<OrderRenderedLocations>();
        }
        public Addresses Address { get; set; }
        public Guid AddressId { get; set; }
        public string? ProviderId { get; set; }
        public Guid? EntityId { get; set; }
        public Entity Entity { get; set; }
        public ICollection<ServiceLocations> ServiceLocations { get; set; }
        public ICollection<OrderRenderedLocations> OrderRenderedLocations { get; set; }
        public ICollection<HoursOfOperation> HoursOfOperations { get; set; }
        public ICollection<ServiceCapabilityLocations> ServiceCapabilityLocations { get; set; }
    }
}