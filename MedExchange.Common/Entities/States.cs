namespace MedExchange.Common.Entities
{
    public class States : BaseEntity
    {
        public States()
        {
            MedicalLicenses = new HashSet<MedicalLicenses>();
        }

        public string StateShortName { get; set; }
        public ICollection<MedicalLicenses> MedicalLicenses { get; set; }
    }
}