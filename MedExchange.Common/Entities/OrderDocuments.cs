namespace MedExchange.Common.Entities
{
    public class OrderDocuments:BaseEntity
    {
        public Guid OrderId { get; set; }
        public Orders Order { get; set; }
        public Guid EntityDocumentId { get; set; }
        public EntityDocuments EntityDocument { get; set; }

        public Guid? DocLanguageId { get; set; }
        public SystemSupportedLanguages DocLanguage { get; set; }
        public string? DocLanguageCustom { get; set; }
    }
}
