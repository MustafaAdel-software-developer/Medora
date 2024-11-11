using AutoMapper;
using MedExchange.ADP.Adapters.Contracts;
using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;
using MedExchange.CON.Connector.Contracts;
using MedExchange.ADP.Models.InputDtos;
using Stripe;

namespace MedExchange.ADP.Adapters.Application
{
    public class ProductAdp : IProductAdp
    {
        private readonly IProduct _iproduct;

        public ProductAdp(IProduct iproduct)
        {
            _iproduct = iproduct;
        }

        public async Task<TOutput> CreateProductAdapter<TOutput>(CreateStripeProduct createStripeProduct, CancellationToken ct)
       where TOutput : StripeProductData
        {
            var data = await _iproduct.CreateProducts(createStripeProduct.Name, createStripeProduct.Description, createStripeProduct.Active, ct);

            // Configure AutoMapper to map from the data type to the output type
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap(data.GetType(), typeof(TOutput));
            });

            // Create a mapper instance
            var mapper = new Mapper(config);

            // Map the data to the output type
            var output = mapper.Map<TOutput>(data);

            return output;
        }

        public async Task<List<TOutput>> SearchProductAdapter<TOutput>(SearchProduct searchProduct, CancellationToken ct)
        where TOutput : StripeProductData
        {
            var data = await _iproduct.SearchProducts(searchProduct.active, searchProduct.name, ct);

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Product, StripeProductData>();
            });

            // Create a mapper instance
            var mapper = new Mapper(config);

            // Map the data to the output type
            var output = mapper.Map<List<TOutput>>(data.Data);

            return output;
        }

        //create product with price adapter
        public async Task<TOutput> CreateProductWithPriceAdapter<TOutput>(CreateProductWithPrice createProductWithPrice, CancellationToken ct)
         where TOutput : ProductWithPriceData, new()
        {
            var data = await _iproduct.CreateProductsWithPrice(
                createProductWithPrice.Name,
                createProductWithPrice.Description ?? "",
                createProductWithPrice.Active,
                createProductWithPrice.Currency,
                createProductWithPrice.Id,
                createProductWithPrice.Amount,
                ct);

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Product, StripeProductData>(); // Mapping Product to ProductData
                cfg.CreateMap<Price, StripePriceData>(); // Mapping Price to PriceData
            });

            var mapper = new Mapper(config);

            // Assuming 'product' is of type Product and 'price' is of type Price
            var productData = mapper.Map<StripeProductData>(data.Product);
            var priceData = mapper.Map<StripePriceData>(data.Price);

            // Combine ProductData and PriceData into ProductWithPriceData
            var productWithPriceData = new ProductWithPriceData
            {
                Product = productData,
                Price = priceData
                // Set other properties if needed
            };

            return (TOutput)productWithPriceData;
        }

        public async Task<TOutput> EditProductAdapter<TOutput>(UpdateStripeProduct updateStripeProduct, CancellationToken ct) where TOutput : StripeProductData
        {
            var data = await _iproduct.EditProduct(updateStripeProduct.Id, updateStripeProduct.Name, updateStripeProduct.Description, updateStripeProduct.Active, ct);

            // Configure AutoMapper to map from the data type to the output type
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap(data.GetType(), typeof(TOutput));
            });

            // Create a mapper instance
            var mapper = new Mapper(config);

            // Map the data to the output type
            var output = mapper.Map<TOutput>(data);

            return output;
        }
    }
}