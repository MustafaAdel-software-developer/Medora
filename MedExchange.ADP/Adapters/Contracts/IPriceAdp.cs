using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;

namespace MedExchange.ADP.Adapters.Contracts
{
    public interface IPriceAdp
    {
        Task<TOutput> CreatePriceAdapter<TOutput>(AddStripePrice addStripePrice, CancellationToken ct)
        where TOutput : StripePriceData;

        Task<TOutput> RetrievePriceAdapter<TOutput>(RetrieveStripePrice retrieveStripePrice, CancellationToken ct)
        where TOutput : StripePriceData;
    }
}