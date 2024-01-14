namespace MedExchange.BAL.Domains.Identification.Dtos
{
    /// <summary>
    /// Data transfer object (DTO) for creating an assignment of due diligence.
    /// </summary>
    public record AssignDueDiligenceForCreateDto : BaseDto
    {
        [JsonIgnore]
        public EntityType EntityType { get; set; }
        /// <summary>
        /// Gets or sets the unique identifier of the identification associated with the due diligence assignment.
        /// </summary>
        public Guid IdentifierId { get; set; }

        /// <summary>
        /// Gets or sets the list of NPIs (National Provider Identifiers) for creating the due diligence assignment.
        /// </summary>
        public List<NPIsForCreateDto>? NPIs { get; set; }

        /// <summary>
        /// Gets or sets the Tax ID associated with the identification.
        /// </summary>
        public string? TaxID { get; set; }

       
        /// <summary>
        /// Gets or sets the list of medical licenses for creating the due diligence assignment (nullable).
        /// </summary>
        public List<MedicalLicenseForCreateDto>? MedicalLicenses { get; set; }

        /// <summary>
        /// Gets or sets the list of taxonomies to be assigned for creating the due diligence assignment.
        /// </summary>
        public List<AssignTaxonomiesForCreateDto> AssignTaxonomies { get; set; }
    }
}