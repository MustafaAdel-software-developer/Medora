namespace MedExchange.BAL.Domains.SmsLinks.Dtos
{
    public record SmsLinksForCreateDto : BaseDto
    {
        public string OriginalLink { get; set; }
        public string ShortLink { get; set; }
        public string LinkShortId { get; set; }
    }
}