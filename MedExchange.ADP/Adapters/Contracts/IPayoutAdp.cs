using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;
using Stripe;

namespace MedExchange.ADP.Adapters.Contracts
{
    public interface IPayoutAdp
    {
        Task<TOutput> CreatePayoutAdapter<TOutput>(AddPayout addPayout, CancellationToken ct)
        where TOutput : AddPayoutData;

        Task<Payout> CreatePayoutAdapterTest(AddPayout addPayout, CancellationToken ct);
    }
}