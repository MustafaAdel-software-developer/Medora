using Stripe;

namespace Medora.CON.CustomReturns
{
    public class PaymentMethodsWithCard
    {
        public List<PaymentMethod> PaymentMethod { get; set; }
        public List<PaymentMethodCard> Card { get; set; }
    }
}