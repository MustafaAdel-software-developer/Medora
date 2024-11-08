using MedExchange.CON.Connector.Contracts;
using Stripe;

namespace MedExchange.CON.Connector.Application
{
    internal class Payout : IPayout
    {
        private readonly PayoutService _payoutService;

        public Payout(PayoutService payoutService)
        {
            _payoutService = payoutService;
        }

        public async Task<Stripe.Payout> CreatePayoutToDebitCard(long amount, string currency, string debitCardId, CancellationToken ct)
        {
            try
            {
                var options = new PayoutCreateOptions
                {
                    Amount = (amount * 100), // Amount in cents
                    Currency = currency,
                    Destination = debitCardId, // Debit card ID or token obtained after saving the card
                };

                return await _payoutService.CreateAsync(options, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }
    }
}