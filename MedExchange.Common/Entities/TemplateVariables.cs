namespace MedExchange.Common.Entities
{
    public class TemplateVariables : BaseEntity
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public bool IsSystem { get; set; }

        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }

    }
}
