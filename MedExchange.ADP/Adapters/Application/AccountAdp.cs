using MedExchange.ADP.Adapters.Contracts;
using MedExchange.ADP.Models.InputDtos;
using MedExchange.CON.Connector.Contracts;
using Stripe;

namespace MedExchange.ADP.Adapters.Application
{
    internal class AccountAdp : IAccountAdp
    {
        private readonly IAccount _account;

        public AccountAdp(IAccount account)
        {
            _account = account;
        }

        //create a new account adapter for a customer
        public async Task<Stripe.Account> CreateAccount(CreateAccount createAccount, CancellationToken ct)
        {
            try
            {
                return await _account.CreateAccount(createAccount.Type, createAccount.Country, createAccount.Email, createAccount.CardPayment, createAccount.Transfer, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }

        //list all accounts
        public async Task<StripeList<Stripe.Account>> ListAllAccounts(CancellationToken ct)
        {
            try
            {
                return await _account.ListAllAccounts(ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }

        //retrieve an account
        public async Task<Stripe.Account> RetrieveAccount(UpdateOrRetriveAccount updateOrRetriveAccount, CancellationToken ct)
        {
            try
            {
                return await _account.RetrieveAccount(updateOrRetriveAccount.AccountId, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }

        //reject an account
        public async Task<Stripe.Account> RejectAccount(UpdateOrRetriveAccount updateOrRetriveAccount, string reason, CancellationToken ct)
        {
            try
            {
                return await _account.RejectAccount(updateOrRetriveAccount.AccountId, reason, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }

        //accept an account

        public async Task<Stripe.Account> AcceptAccount(UpdateOrRetriveAccount updateOrRetriveAccount, CancellationToken ct)
        {
            try
            {
                return await _account.AcceptAccount(updateOrRetriveAccount.AccountId, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }
    }
}