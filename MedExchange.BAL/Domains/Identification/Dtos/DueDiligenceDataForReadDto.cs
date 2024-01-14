namespace MedExchange.BAL.Domains.Identification.Dtos
{
    public record DueDiligenceDataForReadDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the identification id of the practice.
        /// </summary>
        public Guid IdentifierId { get; set; }
        /// <summary>
        /// Gets or sets the tax id of the practice.
        /// </summary>
        public string? TaxID { get; set; }
        /// <summary>
        /// Gets or sets the  identity image path  for the identification.
        /// </summary>
        public FileBase64ReadDto? IdentityImage { get; set; }
        /// <summary>
        /// Gets or sets the IdentityImageType.
        /// </summary>
        public string? IdentityImageType { get; set; }
        /// <summary>
        /// Gets or sets the  selfie image path for the identification.
        /// </summary>
        public FileBase64ReadDto? SelfieImage { get; set; }
        /// <summary>
        /// Gets or sets the entity data of the practice.
        /// </summary>
        public EntityForDetailedReadDto EntityData { get; set; }
        /// <summary>
        /// Gets or sets the assigned Npis of the practice.
        /// </summary>
        public List<NPIsForReadDto> AssignedNpis { get; set; }
        /// <summary>
        /// Gets or sets the assigned medicl licenses of the practice.
        /// </summary>
        public List<MedicalLicenseForReadDto>? AssignedMedicalLicenses { get; set; }
        /// <summary>
        /// Gets or sets the assigned taxonomies of the practice.
        /// </summary>
        public List<AssignTaxonomiesForReadDto> AssignedTaxonomies { get; set; }
    }
}