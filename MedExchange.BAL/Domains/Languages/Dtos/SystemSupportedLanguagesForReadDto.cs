namespace MedExchange.BAL.Domains.Languages.Dtos
{
    public record SystemSupportedLanguagesForReadDto : BaseDto
    {
        public Guid Id { get; set; }
        public string Language { get; set; }
    }
}
