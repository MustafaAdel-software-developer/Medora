using MedExchange.CON.Connector.Contracts;
using Stripe;

namespace MedExchange.CON.Connector.Application
{
    internal class Account : IAccount
    {
        private readonly AccountService _accountService;

        public Account(AccountService accountService)
        {
            _accountService = accountService;
        }

        //create a new account for a customer
        public async Task<Stripe.Account> CreateAccount(string type, string country, string email, bool cardPayment, bool transfer, CancellationToken ct)
        {
            try
            {
                var options = new AccountCreateOptions
                {
                    Type = type,
                    Country = country,
                    Email = email,
                    Capabilities = new AccountCapabilitiesOptions
                    {
                        CardPayments = new AccountCapabilitiesCardPaymentsOptions
                        {
                            Requested = cardPayment,
                        },
                        Transfers = new AccountCapabilitiesTransfersOptions { Requested = transfer },
                    },
                };
                return await _accountService.CreateAsync(options, null, ct);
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
                var options = new AccountListOptions
                {
                    Limit = 3,
                };
                return await _accountService.ListAsync(options, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }

        //retrieve an account
        public async Task<Stripe.Account> RetrieveAccount(string accountId, CancellationToken ct)
        {
            try
            {
                return await _accountService.GetAsync(accountId, null, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }

        //reject an account
        public async Task<Stripe.Account> RejectAccount(string accountId, string reason, CancellationToken ct)
        {
            try
            {
                var options = new AccountRejectOptions
                {
                    Reason = reason,
                };
                return await _accountService.RejectAsync(accountId, options, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }

        //account accept stripe service agreement
        public async Task<Stripe.Account> AcceptAccount(string accountId, CancellationToken ct)
        {
            try
            {
                var options = new AccountUpdateOptions
                {
                    TosAcceptance = new AccountTosAcceptanceOptions
                    {
                        Date = DateTimeOffset.FromUnixTimeSeconds(17025481500).UtcDateTime,
                        Ip = "8.8.8.8",
                    },
                };
                return await _accountService.UpdateAsync(accountId, options, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }
    }
}