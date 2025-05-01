namespace MedExchange.BAL.Domains.TemplateVariable.Dtos
{
    public record TemplateVariablesForReadDto : BaseDto
    {
        public Guid Id { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public bool IsReadOnly { get; set; }
        public Guid EntityId { get; set; }
    }
}
