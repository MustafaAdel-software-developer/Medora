namespace MedExchange.BAL.Domains.SmsLinks.Dtos
{
    public record SmsLinksForUpdateDto : BaseDto
    {
        public string OriginalLink { get; set; }
        public string ShortLink { get; set; }
        public string LinkShortId { get; set; }
    }
}