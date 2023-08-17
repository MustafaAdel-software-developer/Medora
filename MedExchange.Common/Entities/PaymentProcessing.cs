namespace MedExchange.Common.Entities
{
    public class PaymentProcessing : BaseEntity
    {
        public PaymentProcessing()
        {
            PaymentProcessingLogs = new HashSet<PaymentProcessingLogs>();
        }

        public string? TransactionId { get; set; }
        public DateTime? CompletedTransactionDate { get; set; }
        public PaymentProcessingStatus Status { get; set; }
        public Guid OrderId { get; set; }
        public Orders Order { get; set; }
        public string Type { get; set; }
        public Guid? BankAccountId { get; set; }
        public BankAccountInfos BankAccount { get; set; }

        public ICollection<PaymentProcessingLogs> PaymentProcessingLogs { get; set; }
        public StripeTransactions StripeTransactions { get; set; }
    }
}