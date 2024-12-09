namespace MedExchange.BAL.Domains.PaymentProcessing.Dtos
{
    /// <summary>
    /// Represents a data transfer object (DTO) for completing order transactions.
    /// </summary>
    public record CompleteOrderTransactionForCreateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the list of order IDs to complete transactions for.
        /// </summary>
        public List<Guid> OrderIds { get; set; }

        /// <summary>
        /// Gets or sets the transaction ID for the completed transaction.
        /// </summary>
        public string TransactionId { get; set; }
        public string CompletedTransactionDate { get; set; }
        public Guid BankAccountId { get; set; }

    }

}