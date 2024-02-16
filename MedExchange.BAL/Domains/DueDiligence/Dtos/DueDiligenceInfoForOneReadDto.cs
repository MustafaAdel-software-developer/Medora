namespace MedExchange.BAL.Domains.DueDiligence.Dtos
{
    public record DueDiligenceInfoForOneReadDto
    {
        public Guid Id { get; set; }
        public Status Status { get; set; }
        public string UserName { get; set; }
        public string RegisteredPhoneNumber { get; set; }
        public string RegisteredEmail { get; set; }
        public DateTime CreatedAt { get; set; }
        public EntityType EntityType { get; set; }
        public EntityForDetailedReadDto Entity { get; set; }
        public IdentificationForReadDto Identification { get; set; }
        public List<NPIsForReadDto> NPIs { get; set; }
        public List<MedicalLicenseForReadDto>? MedicalLicenses { get; set; }
        public List<AssignTaxonomiesForReadDto> AssignTaxonomies { get; set; }
    }
}