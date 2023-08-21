namespace MedExchange.Common.Dtos.FileUploadDtos
{
    /// <summary>
    /// Data transfer object for file upload operations.
    /// </summary>
    public record FileUploadDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the file details.
        /// </summary>
        public IFormFile? FileDetails { get; set; }

        /// <summary>
        /// Gets or sets the type of the file.
        /// </summary>
        public FileType? FileType { get; set; }

        /// <summary>
        /// Gets or sets the property name of the file.
        /// </summary>
        public FilePropertyName? FilePropertyName { get; set; }
    }

}