using MedExchange.CON.CustomReturns;
using MedExchange.CON.CustomReturns;

namespace MedExchange.CON.Connector.Contracts
{
    public interface Icustomer
    {
        public Task<CustomerWithPaymentMethod> AddStripeCustomerAsync(string name, string cardNumber, long expYear,
            long expMonth, string cvc, string email, string type, CancellationToken ct);

        Task<Stripe.PaymentMethod> AttachNewCardToUser(string customerId, string cardNumber, long expYear, long expMonth, string cvc, string type, CancellationToken ct);

        Task<PaymentMethodsWithCard> ListCustomerPaymentMethods(string customerId, string type, CancellationToken ct);

        Task<Stripe.PaymentMethod> DeleteCustomerPaymentMethod(string paymentMethodId, CancellationToken ct);

        Task<Stripe.PaymentMethod> UpdateCustomerPaymentMethod(string paymentMethodId, string cardNumber, long expYear, long expMonth, string cvc, CancellationToken ct);

        Task<Stripe.PaymentMethod> RetrieveCustomerPaymentMethod(string paymentMethodId, CancellationToken ct);
    }
}