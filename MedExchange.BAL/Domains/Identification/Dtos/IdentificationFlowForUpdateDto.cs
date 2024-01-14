namespace MedExchange.BAL.Domains.Identification.Dtos
{
    public record IdentificationFlowForUpdateDto : BaseDto
    {
        [JsonIgnore]
        public EntityType ModelType { get; set; }
        /// <summary>
        /// Gets or sets the identification id of the practice.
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
    }
}