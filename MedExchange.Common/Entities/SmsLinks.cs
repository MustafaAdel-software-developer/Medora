namespace MedExchange.Common.Entities
{
    public class SmsLinks : BaseEntity
    {
        public string OriginalLink { get; set; }
        public string ShortLink { get; set; }
        public string LinkShortId { get; set; }
    }
}