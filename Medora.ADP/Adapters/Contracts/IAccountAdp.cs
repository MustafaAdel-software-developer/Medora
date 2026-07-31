using Medora.ADP.Adapters.Application;
using Medora.ADP.Models.InputDtos;
using Stripe;

namespace Medora.ADP.Adapters.Contracts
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