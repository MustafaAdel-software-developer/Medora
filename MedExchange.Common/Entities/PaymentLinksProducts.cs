namespace MedExchange.Common.Entities
{
    public class PaymentLinksProducts : BaseEntity
    {
        public Guid PaymentLinkId { get; set; }
        public PaymentLinks PaymentLink { get; set; }
        public Guid ProductPriceId { get; set; }
        public ProductPrices ProductPrice { get; set; }

    }
}
