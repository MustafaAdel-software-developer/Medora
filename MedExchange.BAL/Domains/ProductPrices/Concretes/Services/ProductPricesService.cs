namespace MedExchange.BAL.Domains.ProductPrices.Concretes.Services
{
    public class ProductPricesService : IProductPricesService
    {
        private readonly IProductAdp _productAdp;
        private readonly IProductPricesUnitOfWork _productPricesUnitOfWork;
        private readonly StripeSettings _stripeSettings;

        public ProductPricesService(IProductAdp productAdp, IProductPricesUnitOfWork productPricesUnitOfWork, StripeSettings stripeSettings)
        {
            _productAdp = productAdp;
            _productPricesUnitOfWork = productPricesUnitOfWork;
            _stripeSettings = stripeSettings;
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
        }

        //create products with prices
        public async Task<List<Common.Entities.ProductPrices>> CreateProductsAndPrices(List<CreateProductWithPrice> createProductsWithPrices,
            CancellationToken ct)
        {
            var productsPrices = new List<Common.Entities.ProductPrices>();

            for (int i = 0; i < createProductsWithPrices.Count; i++)
            {
                var createProductWithPrice = createProductsWithPrices[i];

                var productWithPrice = await _productAdp.CreateProductWithPriceAdapter<ProductWithPriceData>(createProductWithPrice, ct);

                // create new instance of product
                var productPrice = new Common.Entities.ProductPrices
                {
                    ProductId = productWithPrice.Product.Id,
                    PriceId = productWithPrice.Price.Id,
                    Name = productWithPrice.Product.Name,
                };

                productsPrices.Add(productPrice);
            }
            // save all product prices in the database
            var addedProductPrices = await _productPricesUnitOfWork.AddRangeAsync(productsPrices);

            return addedProductPrices.ToList();
        }
    }
}