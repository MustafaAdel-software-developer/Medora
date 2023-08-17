namespace MedExchange.Common.Entities
{
    public class ServiceLocations : BaseEntity
    {
        public Guid ServiceId { get; set; }
        public Services Services { get; set; }
        public Guid LocationId { get; set; }
        public Locations Locations { get; set; }
        public bool IsDefault { get; set; } = true;
    }
}