namespace MedExchange.BAL.Domains.TemplateVariable.Dtos
{
    public record TemplateVariablesForUpdateDto : BaseDto
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
