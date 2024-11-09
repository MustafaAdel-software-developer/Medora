using Stripe;

namespace MedExchange.CON.CustomReturns
{
    public class ProductWithPrice
    {
        public Product Product { get; set; }
        public Price Price { get; set; }
    }
}