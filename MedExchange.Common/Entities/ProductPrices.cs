namespace MedExchange.Common.Entities
{
    public class ProductPrices : BaseEntity
    {
        public string ProductId { get; set; }
        public string PriceId { get; set; }
        public PaymentLinksProducts PaymentLinksProduct { get; set; }
    }
}