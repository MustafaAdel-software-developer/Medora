namespace MedExchange.ADP.Models.OutputDtos
{
    public record RetrievePaymentData
    {
        public string Id { get; set; }
        public string Amount { get; set; }
        public string AmountCapturable { get; set; }
        public string AmountReceived { get; set; }
        public string CustomerId { get; set; }
        public string Currency { get; set; }
        public string Description { get; set; }
        public string PaymentMethodId { get; set; }
        public string Status { get; set; }
        public Dictionary<string, string> MetaData { get; set; }
    }
}