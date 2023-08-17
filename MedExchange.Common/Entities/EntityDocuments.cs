namespace MedExchange.Common.Entities
{
    public class EntityDocuments:BaseEntity
    {
        public EntityDocuments() 
        {
            OrderDocuments=new HashSet<OrderDocuments>();
        }
        public Guid DocumentId { get; set; }
        public string DocumentTitle { get; set; }
        public string InternalDescription { get; set; }
        public string ExternalDescription { get; set; }
        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }
        public ICollection<OrderDocuments> OrderDocuments { get; set; }

        public Guid? DocLanguageId { get; set; }
        public SystemSupportedLanguages DocLanguage { get; set; }
        public string? DocLanguageCustom { get; set; }

    }
}
