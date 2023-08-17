namespace MedExchange.Common.Entities
{
    public class ServiceCapabilities : BaseEntity
    {
        public ServiceCapabilities()
        {
            ServiceCapabilityCategories = new HashSet<ServiceCapabilityCategories>();
            ServiceCapabilityLocations = new HashSet<ServiceCapabilityLocations>();
        }
        public string Title { get; set; }
        public string TagTitle { get; set; }
        public string? Description { get; set; }
        public bool IsApplyForAllLocations { get; set; }

        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }

        public ICollection<ServiceCapabilityCategories> ServiceCapabilityCategories { get; set; }
        public ICollection<ServiceCapabilityLocations> ServiceCapabilityLocations { get; set; }
    }
}
