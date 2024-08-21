namespace MedExchange.BAL.Domains.EntityDocument.Dtos
{
    public class EntityDocumentsForDetailedReadDto
    {
        public Guid Id { get; set; }
        [JsonIgnore]
        public Guid DocumentId { get; set; }
        public string DocumentTitle { get; set; }
        public string InternalDescription { get; set; }
        public string ExternalDescription { get; set; }

        public Guid? DocLanguageId { get; set; }
        public string? Language { get; set; }
    }
}
