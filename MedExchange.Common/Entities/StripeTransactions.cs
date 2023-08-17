namespace MedExchange.Common.Entities
{
    public class StripeTransactions : BaseEntity
    {
        public string? PaymentIntentId { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public PaymentMethods PaymentMethod { get; set; }
        public Guid? PaymentLinkId { get; set; }
        public PaymentLinks PaymentLink { get; set; }
        public PaymentProcessing PaymentProcessing { get; set; }
        public Guid PaymentProcessingId { get; set; }
    }
}