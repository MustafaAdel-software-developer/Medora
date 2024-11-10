using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;
using MedExchange.ADP.Models.InputDtos;

namespace MedExchange.ADP.Adapters.Contracts
{
    public interface IProductAdp
    {
        Task<TOutput> CreateProductAdapter<TOutput>(CreateStripeProduct createStripeProduct, CancellationToken ct)
        where TOutput : StripeProductData;
        Task<TOutput> EditProductAdapter<TOutput>(UpdateStripeProduct updateStripeProduct, CancellationToken ct)
        where TOutput : StripeProductData;

        Task<List<TOutput>> SearchProductAdapter<TOutput>(SearchProduct searchProduct, CancellationToken ct)
        where TOutput : StripeProductData;

        Task<TOutput> CreateProductWithPriceAdapter<TOutput>(CreateProductWithPrice createProductWithPrice, CancellationToken ct)
         where TOutput : ProductWithPriceData, new();
    }
}