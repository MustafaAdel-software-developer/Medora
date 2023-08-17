namespace MedExchange.Common.Entities
{
    public class ServiceCapabilityLocations : BaseEntity
    {
        public Guid ServiceCapabilityId { get; set; }
        public ServiceCapabilities ServiceCapability { get; set; }

        public Guid LocationId { get; set; }
        public Locations Location { get; set; }
    }
}