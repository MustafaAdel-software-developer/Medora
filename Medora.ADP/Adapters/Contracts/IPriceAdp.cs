using Medora.ADP.Models.InputDtos;
using Medora.ADP.Models.OutputDtos;

namespace Medora.ADP.Adapters.Contracts
{
    public interface IPriceAdp
    {
        Task<TOutput> CreatePriceAdapter<TOutput>(AddStripePrice addStripePrice, CancellationToken ct)
        where TOutput : StripePriceData;

        Task<TOutput> RetrievePriceAdapter<TOutput>(RetrieveStripePrice retrieveStripePrice, CancellationToken ct)
        where TOutput : StripePriceData;
    }
}