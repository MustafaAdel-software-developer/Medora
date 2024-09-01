namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record OrdersForTransactionTrackingReadDto : BaseDto
    {
        public Guid Id { get; set; }
        public string OrderById { get; set; }
        public long OrderTrackingNumber { get; set; }
        public Guid EntityId { get; set; }
        public string OrderedBy { get; set; }
        public string OfferedBy { get; set; }
        public decimal Charge { get; set; }
        public decimal Fees { get; set; }
        public decimal ServiceCharg { get; set; }
        public DateTime OrderedDate { get; set; }
        public PaymentProcessingStatus? Status { get; set; } = 0;
        public string TransactionId { get; set; }
        public int Count { get; set; }
        [JsonIgnore]
        public Entity Entity { get; set; }
        [JsonIgnore]
        public Services Service { get; set; }
        [JsonIgnore]
        public Common.Entities.PaymentProcessing PaymentProcessing { get; set; }
    }
}