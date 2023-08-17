namespace MedExchange.Common.Entities
{
    public class MedicalLicenses : BaseEntity
    {
        public string LicenseNumber { get; set; }
        public Guid IdentifierId { get; set; }
        public Identifications Identifier { get; set; }
        public Guid StateId { get; set; }
        public States States { get; set; }
    }
}