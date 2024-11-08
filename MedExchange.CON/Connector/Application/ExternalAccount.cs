namespace MedExchange.CON.Connector.Application
{
    internal class ExternalAccount : Contracts.IExternalAccount
    {
        //create a new external account(card or bank account) for a customer
        //public async Task<Stripe.ExternalAccount> CreateExternalAccount(string customerId, string externalAccountToken, CancellationToken ct)
        //{
        //    try
        //    {
        //        var options = new ExternalAccountCreateOptions
        //        {
        //            ExternalAccount = externalAccountToken,

        //        };
        //        var service = new ExternalAccountService();
        //        var externalAccount = await service.CreateAsync(customerId, options, null, ct);
        //        return externalAccount;
        //    }
        //    catch (StripeException e)
        //    {
        //        Handle Stripe exception or log the error
        //        throw e;
        //    }
        //}
    }
}