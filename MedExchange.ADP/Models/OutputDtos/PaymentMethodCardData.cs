namespace MedExchange.ADP.Models.OutputDtos
{
    public record PaymentMethodCardData
    {
        public string Country { get; set; }
        public string Last4 { get; set; }
        public string Brand { get; set; }
        public string ExpMonth { get; set; }
        public string ExpYear { get; set; }
        public string Funding { get; set; }
        public string Name { get; set; }
        public string Fingerprint { get; set; }
    }
}