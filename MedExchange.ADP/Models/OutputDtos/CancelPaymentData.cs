namespace MedExchange.ADP.Models.OutputDtos
{
    public record CancelPaymentData
    {
        public string Id { get; set; }

        public string Status { get; set; }

        public string amountReceived { get; set; }

        public string Description { get; set; }
    }
}