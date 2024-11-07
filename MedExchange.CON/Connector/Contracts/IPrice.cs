namespace MedExchange.CON.Connector.Contracts
{
    public interface IPrice
    {
        Task<Stripe.Price> CreatePrice(string currency, long unitAmount, string name, CancellationToken ct);

        Task<Stripe.Price> RetrievePrice(string priceId, CancellationToken ct);
    }
}