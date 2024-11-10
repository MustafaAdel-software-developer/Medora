namespace MedExchange.ADP.Models.OutputDtos
{
    public record PaymentMethodData
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string CustomerId { get; set; }
    }
}