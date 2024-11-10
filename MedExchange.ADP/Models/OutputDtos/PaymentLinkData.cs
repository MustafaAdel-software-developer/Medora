namespace MedExchange.ADP.Models.OutputDtos
{
    public record PaymentLinkData
    {
        public string Id { get; set; }
        public string Url { get; set; }
        public string Currency { get; set; }
        public bool Active { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentIntentId { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string ClientSecret { get; set; }
        public string CustomerEmail { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}