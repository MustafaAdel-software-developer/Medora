namespace MedExchange.BAL.Domains.Identification.Dtos
{
    public record IncompleteIdentificationForReadDto
    {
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
        /// Gets or sets the IdentityImageType.
        /// </summary>
        public string? SelfieImageType { get; set; }
    }
}
