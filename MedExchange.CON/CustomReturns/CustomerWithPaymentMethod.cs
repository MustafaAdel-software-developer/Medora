using Stripe;

namespace MedExchange.CON.CustomReturns
{
    public class CustomerWithPaymentMethod
    {
        public Customer Customer { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
    }
}