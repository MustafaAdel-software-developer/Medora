namespace MedExchange.BAL.Domains.StripeTransactions.Dtos
{
    public record StripeTransactionsForCreateDto : BaseDto
    {
        public Guid? PaymentMethodId { get; set; }
        public Guid ModelId { get; set; }
        public string ModelType { get; set; }
        public Guid? PaymentLinkId { get; set; }
        public Guid OrderId { get; set; }
    }
}