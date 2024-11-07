namespace MedExchange.CON.Connector.Contracts
{
    public interface IPayout
    {
        Task<Stripe.Payout> CreatePayoutToDebitCard(long amount, string currency, string debitCardId, CancellationToken ct);
    }
}