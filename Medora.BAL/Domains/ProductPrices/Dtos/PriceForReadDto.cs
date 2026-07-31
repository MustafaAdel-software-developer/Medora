namespace Medora.BAL.Domains.ProductPrices.Dtos
{
    public record PriceForReadDto : StripePriceData
    {
        public bool LiveMode { get; set; }
    }
}