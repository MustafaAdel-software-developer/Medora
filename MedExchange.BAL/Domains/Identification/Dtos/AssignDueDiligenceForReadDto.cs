namespace MedExchange.BAL.Domains.Identification.Dtos
{
    public record AssignDueDiligenceForReadDto
    {
        /// <summary>
        /// Gets or sets the list of npis.
        /// </summary>
        public List<NPIsForReadDto> NPIs { get; set; }
        /// <summary>
        /// Gets or sets the list of medical licenses.
        /// </summary>
        public List<MedicalLicenseForReadDto>? MedicalLicenses { get; set; }
        /// <summary>
        /// Gets or sets the list of assigned taxonomies.
        /// </summary>
        public List<AssignTaxonomiesForReadDto> AssignTaxonomies { get; set; }
    }
}