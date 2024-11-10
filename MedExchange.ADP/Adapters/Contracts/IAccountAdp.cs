using MedExchange.ADP.Adapters.Application;
using MedExchange.ADP.Models.InputDtos;
using Stripe;

namespace MedExchange.ADP.Adapters.Contracts
{
    public interface IAccountAdp
    {
        Task<Stripe.Account> CreateAccount(CreateAccount createAccount, CancellationToken ct);

        Task<StripeList<Stripe.Account>> ListAllAccounts(CancellationToken ct);

        Task<Stripe.Account> RetrieveAccount(UpdateOrRetriveAccount updateOrRetriveAccount, CancellationToken ct);

        Task<Stripe.Account> RejectAccount(UpdateOrRetriveAccount updateOrRetriveAccount, string reason, CancellationToken ct);

        Task<Stripe.Account> AcceptAccount(UpdateOrRetriveAccount updateOrRetriveAccount, CancellationToken ct);
    }
}