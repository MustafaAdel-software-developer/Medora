namespace MedExchange.BAL.Domains.Identification.Dtos
{
    public record IndividualVerificationForUpdateDto : BaseDto
    {
        public IndividualVerificationForUpdateDto()
        {
            Identification = new IdentificationForUpdateDto();
            EntityImageFile = new FileUploadDto();
        }
        public IdentificationForUpdateDto Identification { get; set; }

        public AddressesForUpdateDto PrimaryAddress { get; set; }
        public List<NPIsForUpdateDto> NPIs { get; set; }

        /// <summary>
        /// Gets or sets the list of medical licenses for creating the due diligence assignment (nullable).
        /// </summary>
        public List<MedicalLicenseForUpdateDto> MedicalLicenses { get; set; }

        /// <summary>
        /// Gets or sets the list of taxonomies to be assigned for creating the due diligence assignment.
        /// </summary>
        public List<AssignTaxonomiesForUpdateDto> AssignTaxonomies { get; set; }
        /// <summary>
        /// Gets or sets the file upload information for the entity image associated with the identification.
        /// </summary>
        public FileUploadDto? EntityImageFile { get; set; }
        [JsonIgnore]
        public bool IsDueDiligenceDataChanged { get; set; } = false;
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
