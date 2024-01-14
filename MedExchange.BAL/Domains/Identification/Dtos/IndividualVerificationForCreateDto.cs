namespace MedExchange.BAL.Domains.Identification.Dtos
{
    public record IndividualVerificationForCreateDto : BaseDto
    {
        public IndividualVerificationForCreateDto()
        {
            Identification = new IdentificationForCreateDto();
            PrimaryAddress = new AddressesForCreateDto();
            NPIs = new List<NPIsForCreateDto>();
            MedicalLicenses = new List<MedicalLicenseForCreateDto>();
            AssignTaxonomies = new List<AssignTaxonomiesForCreateDto>();
        }
        public IdentificationForCreateDto Identification { get; set; }
        /// <summary>
        /// Gets or sets the list of NPIs (National Provider Identifiers) for creating the due diligence assignment.
        /// </summary>
        public AddressesForCreateDto PrimaryAddress { get; set; }
        /// <summary>
        /// Gets or sets the list of NPIs (National Provider Identifiers) for creating the due diligence assignment.
        /// </summary>
        public List<NPIsForCreateDto> NPIs { get; set; }

        /// <summary>
        /// Gets or sets the list of medical licenses for creating the due diligence assignment (nullable).
        /// </summary>
        public List<MedicalLicenseForCreateDto> MedicalLicenses { get; set; }

        /// <summary>
        /// Gets or sets the list of taxonomies to be assigned for creating the due diligence assignment.
        /// </summary>
        public List<AssignTaxonomiesForCreateDto> AssignTaxonomies { get; set; }
    }
}