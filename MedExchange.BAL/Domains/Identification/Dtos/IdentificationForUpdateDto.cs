namespace MedExchange.BAL.Domains.Identification.Dtos
{
    /// <summary>
    /// Data transfer object (DTO) for updating an identification record.
    /// </summary>
    public record IdentificationForUpdateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the model type of the EntityType.
        /// </summary>
        public EntityType ModelType { get; set; }

        /// <summary>
        /// Gets or sets the updated Tax ID associated with the identification (nullable).
        /// </summary>
        public string TaxID { get; set; }

        /// <summary>
        /// Gets or sets the file upload information for the identity image associated with the identification.
        /// </summary>
        public FileUploadDto? IdentityImageFile { get; set; }
        /// <summary>
        /// Gets or sets the file upload information for the selfie image associated with the identification.
        /// </summary>
        public FileUploadDto? SelfieImageFile { get; set; }

        public string? ApplicationUserId { get; set; }
        public Guid? EntityId { get; set; }
    }
}