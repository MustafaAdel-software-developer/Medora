namespace MedExchange.ADP.Models.OutputDtos
{
    public record AddPayoutData
    {
        public string Id { get; set; }
        public string Status { get; set; }
        public string Currency { get; set; }
        public long Amount { get; set; }
        public string Destenation { get; set; }
        public string FailureCode { get; set; }
        public string Type { get; set; }
        public string BalanceTransaction { get; set; }
        public string Description { get; set; }
    }
}