namespace MedExchange.BAL.Domains.Identification.Dtos
{
    public record IncompleteIdentificationForCreateDto
    {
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
