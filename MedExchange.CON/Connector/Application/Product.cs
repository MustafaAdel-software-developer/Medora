using MedExchange.CON.Connector.Contracts;
using MedExchange.CON.CustomReturns;
using Stripe;

namespace MedExchange.CON.Connector.Application
{
    internal class Product : IProduct
    {
        private readonly ProductService _productService;

        public Product(ProductService productService)
        {
            _productService = productService;
        }

        public async Task<StripeSearchResult<Stripe.Product>> SearchProducts(bool stripeSearchActive, string stripeSearchName, CancellationToken ct)
        {
            try
            {
                var options = new ProductSearchOptions
                {
                    Query = $"active:'{stripeSearchActive}' AND name:'{stripeSearchName}'"
                };

                return await _productService.SearchAsync(options, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or return null/throw the exception as needed
                throw e;
            }
        }

        public async Task<Stripe.Product> CreateProducts(string name, string description, bool active, CancellationToken ct)
        {
            try
            {
                var options = !string.IsNullOrWhiteSpace(description) ? new ProductCreateOptions
                {
                    Name = name,
                    Description = description,
                    Active = active
                } : new ProductCreateOptions
                {
                    Name = name,
                    Active = active
                };

                var service = new ProductService();
                return await service.CreateAsync(options, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or return null/throw the exception as needed
                throw e;
            }
        }
        public async Task<Stripe.Product> EditProduct(string id, string name, string description, bool active, CancellationToken ct)
        {
            Stripe.Product product;

            try
            {
                product = await _productService.GetAsync(id);
                if (name.Length > 245)
                    name = name.Substring(0, 245);
                product.Name = name;
                product.Description = description;
                product.Active = active;
                var options = !string.IsNullOrWhiteSpace(description) ? new ProductUpdateOptions
                {
                    Name = name,
                    Description = description,
                    Active = active,
                } : new ProductUpdateOptions
                {
                    Name = name,
                    Active = active,
                };
                return await _productService.UpdateAsync(id, options, null, ct);
            }
            catch (StripeException ex)
            {
                if (ex.StripeError.Code == "resource_missing")
                    return null;
                else
                {
                    throw ex;
                }
            }
        }

        //create product with price
        public async Task<ProductWithPrice> CreateProductsWithPrice(string name, string description, bool active, string currency, string id, decimal amount, CancellationToken ct)
        {
            try
            {
                if (name.Length > 245)
                    name = name.Substring(0, 245);

                var options = !string.IsNullOrWhiteSpace(description) ? new ProductCreateOptions
                {
                    Name = name,
                    Description = description,
                    Active = active,
                    Id = id
                } : new ProductCreateOptions
                {
                    Name = name,
                    Active = active,
                    Id = id
                };
                Stripe.Product product;

                try
                {
                    product = await _productService.GetAsync(id);

                    // ?? Check if product is inactive
                    if (!product.Active || !string.Equals(product.Name, name, StringComparison.OrdinalIgnoreCase))
                    {
                        var updateOptions = new ProductUpdateOptions
                        {
                            Active = true,
                            Name = name,
                        };
                        product = await _productService.UpdateAsync(id, updateOptions, null, ct);
                    }
                }
                catch (StripeException ex)
                {
                    if (ex.StripeError.Code == "resource_missing")
                    {
                        product = await _productService.CreateAsync(options, null, ct);
                    }
                    else
                    {
                        throw ex;
                    }
                }
                var priceOptions = new PriceCreateOptions
                {
                    UnitAmount = (long)(Math.Round(amount, 2) * 100),
                    Currency = currency,
                    Product = product.Id,
                };

                var priceService = new PriceService();
                var price = await priceService.CreateAsync(priceOptions, null, ct);

                // Create ProductWithPrice object and assign product and price
                var productWithPrice = new ProductWithPrice
                {
                    Product = product,
                    Price = price,
                };

                return productWithPrice;
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or return null/throw the exception as needed
                throw e;
            }
        }
    }
}