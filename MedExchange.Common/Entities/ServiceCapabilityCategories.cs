namespace MedExchange.Common.Entities
{
    public class ServiceCapabilityCategories : BaseEntity
    {
        public Guid ServiceCapabilityId { get; set; }
        public ServiceCapabilities ServiceCapability { get; set; }

        public Guid CategoryId { get; set; }
        public Categories Category { get; set; }
    }
}
