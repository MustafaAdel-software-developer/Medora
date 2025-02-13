namespace MedExchange.BAL.Domains.ProductPrices.Dtos
{
    public record PriceForReadDto : StripePriceData
    {
        public bool LiveMode { get; set; }
    }
}