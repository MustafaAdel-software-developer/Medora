using Stripe.Checkout;

namespace MedExchange.CON.Connector.Contracts
{
    public interface IPaymentLink
    {
        Task<Session> CreatePaymentLink(List<SessionLineItemOptions> sessionLineItems, string description, string SuccessUrl, string CancelUrl, string captureMethod, string mode, CancellationToken ct);

        Task<Stripe.StripeList<Stripe.LineItem>> GetPaymentLinkLineItem(string sessionId, CancellationToken ct);

        Task<Session> GetPaymentLink(string paymentIntent, CancellationToken ct);

        Task<Session> ExpirePaymentLink(string sessionId, CancellationToken ct);

        Task<Session?> GetSessionStatus(string sessionId, CancellationToken ct);

        Task<SessionCustomerDetails?> GetPaymentLinkCustomerEmail(string paymentIntent,
            CancellationToken ct);
    }
}