namespace MedExchange.BAL.Domains.StripeTransactions.Dtos
{
    public record StripeTransactionsForUpdateDto : BaseDto
    {
        public string PaymentLinkId { get; set; }
        public string PaymentIntentId { get; set; }
        public PaymentProcessingStatus Status { get; set; }
        public string Type { get; set; }
        public string Notes { get; set; }
    }
}