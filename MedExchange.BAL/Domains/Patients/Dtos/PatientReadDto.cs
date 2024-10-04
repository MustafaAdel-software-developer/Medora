namespace MedExchange.BAL.Domains.Patients.Dtos
{
    public record PatientReadDto
    {
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Name { get; set; }
        public string DateOfBirth { get; set; }
    }
}
