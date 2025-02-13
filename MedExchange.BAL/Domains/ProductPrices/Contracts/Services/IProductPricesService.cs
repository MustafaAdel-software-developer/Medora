namespace MedExchange.BAL.Domains.ProductPrices.Contracts.Services
{
    public interface IProductPricesService
    {
        Task<List<Common.Entities.ProductPrices>> CreateProductsAndPrices(List<CreateProductWithPrice> createProductsWithPrices,
            CancellationToken ct);
    }
}