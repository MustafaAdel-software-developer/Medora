using Stripe;

namespace MedExchange.CON.Connector.Contracts
{
    public interface IInternalPayment
    {
        Task<PaymentIntent> AddStripePaymentAsync(string customerID, decimal amount, string currency,
            string receiptEmail, string description, string url, string CaptureMethod, string paymentMethodId,
            string name, string email, string requestKey, CancellationToken ct);

        Task<PaymentIntent> CancelStripePaymentIntent(string intentID, CancellationToken ct);

        Task<PaymentIntent> CaptureStripePayment(string intentID, CancellationToken ct);

        Task<Refund> RefundStripePayment(string intentID, long? amount, CancellationToken ct);

        Task<PaymentIntent> GetStripePaymentIntent(string intentID, CancellationToken ct);
    }
}