namespace MedExchange.BAL.Domains.Identification.Dtos
{
    /// <summary>
    /// Data transfer object (DTO) for creating an identification record.
    /// </summary>
    public record IdentificationForCreateDto : BaseDto
    {
        [JsonIgnore]
        public EntityType ModelType { get; set; }

        /// <summary>
        /// Gets or sets the Tax ID associated with the identification.
        /// </summary>
        public string ?TaxID { get; set; }
        /// <summary>
        /// Gets or sets the file upload information for the identity image associated with the identification.
        /// </summary>
        public FileUploadDto? IdentityImageFile { get; set; }
        /// <summary>
        /// Gets or sets the file upload information for the selfie image associated with the identification.
        /// </summary>
        public FileUploadDto? SelfieImageFile { get; set; }
        public string? ApplicationUserId { get; set; }
    }
}