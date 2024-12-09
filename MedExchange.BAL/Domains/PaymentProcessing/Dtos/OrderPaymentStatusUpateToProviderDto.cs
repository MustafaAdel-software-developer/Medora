namespace MedExchange.BAL.Domains.PaymentProcessing.Dtos
{
    public record OrderPaymentStatusUpateToProviderDto : BaseDto
    {
        public string ProviderUserId { get; set; }
        public string OrderedByUserId { get; set; }
        public Guid OrderedEntityId { get; set; }
        public long OrderNumber { get; set; }
        public PaymentProcessingStatus PaymentProcessingStatus { get; set; }
        public OrderStatus OrderStatus { get; set; }
    }
}