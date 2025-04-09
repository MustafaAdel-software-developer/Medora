namespace MedExchange.BAL.Domains.SmsLinks.Dtos
{
    public record SmsLinksForReadDto : BaseDto
    {
        public string OriginalLink { get; set; }
        public string ShortLink { get; set; }
        public string LinkShortId { get; set; }
    }
}