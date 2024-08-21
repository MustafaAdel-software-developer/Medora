namespace MedExchange.BAL.Domains.EntityDocument.Dtos
{
    public record EntityDocumentsForReadDto:BaseDto
    {
        public Guid Id { get; set; }
        [JsonIgnore]
        public Guid DocumentId { get; set; }
        public string DocumentTitle { get; set; }
        public string DocumentDescription { get; set; }
        public string DocumentUrl { get; set; } = string.Empty;

        public Guid? DocLanguageId { get; set; }
        public string? Language { get; set; }
        public string? DocLanguageCustom { get; set; }
    }
}
