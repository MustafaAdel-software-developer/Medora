using MedExchange.CON.Connector.Contracts;
using Stripe;

namespace MedExchange.CON.Connector.Application
{
    internal class Price : IPrice
    {
        private readonly PriceService _priceService;

        public Price(PriceService priceService)
        {
            _priceService = priceService;
        }

        public async Task<Stripe.Price> CreatePrice(string currency, long unitAmount, string name, CancellationToken ct)
        {
            try
            {
                var options = new PriceCreateOptions
                {
                    Currency = currency,
                    UnitAmount = (unitAmount * 100),
                    ProductData = new PriceProductDataOptions { Name = name },
                };
                return await _priceService.CreateAsync(options, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or return null/throw the exception as needed
                throw e;
            }
        }

        //retrieve price
        public async Task<Stripe.Price> RetrievePrice(string priceId, CancellationToken ct)
        {
            try
            {
                return await _priceService.GetAsync(priceId, null, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or return null/throw the exception as needed
                throw e;
            }
        }
    }
}