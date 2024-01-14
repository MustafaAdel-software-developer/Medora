namespace MedExchange.BAL.Domains.Identification.Dtos
{
    public record DueDiligenceDataForUpdateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the identification data of the practice.
        /// </summary>
        public IdentificationFlowForUpdateDto Identification { get; set; }
        /// <summary>
        /// Gets or sets the entity data of the practice.
        /// </summary>
        public EntityForDetailedUpdateDto? EntityData { get; set; }
        /// <summary>
        /// Gets or sets the home primary address of the individual practice.
        /// </summary>
        public AddressesForUpdateDto? HomePrimaryAddress { get; set; }
        /// <summary>
        /// Gets or sets the list of assigned npis of the practice.
        /// </summary>
        public List<NPIsForUpdateDto>? NPIs { get; set; }
        /// <summary>
        /// Gets or sets the list of assigned medical licenses of the practice.
        /// </summary>
        public List<MedicalLicenseForUpdateDto>? MedicalLicenses { get; set; }
        /// <summary>
        /// Gets or sets the list of assigned taxonomies of the practice.
        /// </summary>
        public List<AssignTaxonomiesForUpdateDto> AssignTaxonomies { get; set; }
        [JsonIgnore]
        public bool IsDueDiligenceDataChanged { get; set; } = false;
    }
}