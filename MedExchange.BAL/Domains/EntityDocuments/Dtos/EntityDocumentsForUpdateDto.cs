namespace MedExchange.BAL.Domains.EntityDocument.Dtos
{
    public record EntityDocumentsForUpdateDto:BaseDto
    {
        public FileUploadDto Document { get; set; }
        public string DocumentTitle { get; set; }
        public string InternalDescription { get; set; }
        public string ExternalDescription { get; set; }

        public Guid? DocLanguageId { get; set; }
        public string? DocLanguageCustom { get; set; }
    }
}
