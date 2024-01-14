namespace MedExchange.BAL.Domains.Identification.Dtos
{
    public record IndividualVerificationForReadDto : BaseDto
    {
        public IndividualVerificationForReadDto()
        {
            Identification = new IdentificationForReadDto();
        }
        public Guid IdentifierId { get; set; }
        public IdentificationForReadDto Identification { get; set; }
        public AddressesForReadDto PrimaryAddress { get; set; }
        public List<NPIsForReadDto> NPIs { get; set; }

        /// <summary>
        /// Gets or sets the list of medical licenses for creating the due diligence assignment (nullable).
        /// </summary>
        public List<MedicalLicenseForReadDto> MedicalLicenses { get; set; }

        /// <summary>
        /// Gets or sets the list of taxonomies to be assigned for creating the due diligence assignment.
        /// </summary>
        public List<AssignTaxonomiesForReadDto> AssignTaxonomies { get; set; }
        /// <summary>
        /// Gets or sets the Description of the entity.
        /// </summary>
        public string? Description { get; set; }
        public string? EntityImage { get; set; }
        /// <summary>
        /// Gets or sets the TechnicalSupportName of the entity.
        /// </summary>
        public string? TechnicalSupportName { get; set; }
        /// <summary>
        /// Gets or sets the TechnicalSupportPhoneNumber of the entity.
        /// </summary>
        public string? TechnicalSupportPhoneNumber { get; set; }
        /// <summary>
        /// Gets or sets the TechnicalSupportEmail of the entity.
        /// </summary>
        public string? TechnicalSupportEmail { get; set; }
    }
}