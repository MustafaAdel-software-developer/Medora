namespace MedExchange.Common.Entities
{
    public class Identifications : BaseEntity
    {
        public Identifications()
        {
            AssignTaxonomies = new HashSet<AssignTaxonomies>();
            MedicalLicenses = new HashSet<MedicalLicenses>();
            Npis = new HashSet<NPIs>();
        }

        public EntityType ModelType { get; set; }
        public string ModelId { get; set; }
        public string? TaxID { get; set; }
        public string? IdentityImageId { get; set; }
        public string? SelfieImageId { get; set; }
        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public Guid? EntityId { get; set; }
        public Entity Entity { get; set; }
        public DueDiligenceVerificationQueues DueDiligenceVerificationQueues { get; set; }
        public ICollection<AssignTaxonomies> AssignTaxonomies { get; set; }
        public ICollection<MedicalLicenses> MedicalLicenses { get; set; }
        public ICollection<NPIs> Npis { get; set; }
    }
}