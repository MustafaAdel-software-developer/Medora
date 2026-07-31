using Medora.BAL.Domains.ProductPrices.Dtos;

namespace Medora.BAL.Domains.PaymentLinks.Dtos
{
    public record ProductWithPriceForReadDto 
    {
        public Guid Id { get; set; }
        public string ProductId { get; set; }
        public string PriceId { get; set; }
        public string Name { get; set; }
    }
}