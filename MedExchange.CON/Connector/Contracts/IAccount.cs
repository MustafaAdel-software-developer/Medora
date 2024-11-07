using Stripe;

namespace MedExchange.CON.Connector.Contracts
{
    public interface IAccount
    {
        Task<Stripe.Account> CreateAccount(string type, string country, string email, bool cardPayment, bool transfer, CancellationToken ct);

        Task<StripeList<Stripe.Account>> ListAllAccounts(CancellationToken ct);

        Task<Stripe.Account> RetrieveAccount(string accountId, CancellationToken ct);

        Task<Stripe.Account> RejectAccount(string accountId, string reason, CancellationToken ct);

        Task<Stripe.Account> AcceptAccount(string accountId, CancellationToken ct);
    }
}