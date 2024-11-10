namespace MedExchange.ADP.Models.OutputDtos
{
    public record ProductWithPriceData
    {
        public StripeProductData Product { get; set; }
        public StripePriceData Price { get; set; }
    }
}