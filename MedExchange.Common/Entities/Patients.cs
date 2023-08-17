namespace MedExchange.Common.Entities
{
    public class Patients : BaseEntity
    {
        public string PhoneNumber { get; set; }
        public bool TwilioOptedIn { get; set; }
        public string? MedicalRecordNumber { get; set; }
        public Guid OrderId { get; set; }
        public Orders Order { get; set; }
    }
}