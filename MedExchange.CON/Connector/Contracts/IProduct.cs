using MedExchange.CON.CustomReturns;
using Stripe;

namespace MedExchange.CON.Connector.Contracts
{
    public interface IProduct
    {
        Task<Product> CreateProducts(string name, string description, bool active, CancellationToken ct);
        Task<Product> EditProduct(string id, string name, string description, bool active, CancellationToken ct);
        Task<StripeSearchResult<Product>> SearchProducts(bool stripeSearchActive, string stripeSearchName, CancellationToken ct);
        Task<ProductWithPrice> CreateProductsWithPrice(string name, string description, bool active, string currency, string id, decimal amount, CancellationToken ct);
    }
}