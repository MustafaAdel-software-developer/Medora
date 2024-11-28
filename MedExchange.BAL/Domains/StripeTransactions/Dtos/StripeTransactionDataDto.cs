namespace MedExchange.BAL.Domains.StripeTransactions.Dtos
{
    public record StripeTransactionDataDto
    {
        public string ReceiptUrl { get; set; }
        public long AmountPaid { get; set; }
        public DateTime Date { get; set; }
        public string ReceiptNumber { get; set; }
        public string CardLast4 { get; set; }
        public string Brand { get; set; }
        public string ServiceName { get; set; }
        public long OrderTrackingNumber { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}