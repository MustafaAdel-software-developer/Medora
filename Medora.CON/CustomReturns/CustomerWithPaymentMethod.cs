using Stripe;

namespace Medora.CON.CustomReturns
{
    public class CustomerWithPaymentMethod
    {
        public Customer Customer { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
    }
}