namespace MedExchange.BAL.Domains.PaymentProcessing.Dtos
{
    public record TransactionsForReadDto : BaseDto
    {
        public Guid Id { get; set; }
        public long OrderNumber { get; set; }
        public string ServiceName { get; set; }
        [JsonIgnore]
        public Common.Entities.Orders Order { get; set; }
        public string OrderedBy { get; set; }
        public string TransactionId { get; set; }
        [JsonIgnore]
        public Guid EntityId { get; set; }
        public string OrderingProviderImage { get; set; }
        public DateTime? ResultedAt { get; set; }
        public DateTime? CompletedTransactionDate { get; set; }
        public string Type { get; set; }
        public decimal Charge { get; set; }
        public int Count { get; set; }
    }
}
