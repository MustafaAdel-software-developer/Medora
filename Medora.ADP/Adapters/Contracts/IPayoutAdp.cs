using Medora.ADP.Models.InputDtos;
using Medora.ADP.Models.OutputDtos;
using Stripe;

namespace Medora.ADP.Adapters.Contracts
{
    public interface IPayoutAdp
    {
        Task<TOutput> CreatePayoutAdapter<TOutput>(AddPayout addPayout, CancellationToken ct)
        where TOutput : AddPayoutData;

        Task<Payout> CreatePayoutAdapterTest(AddPayout addPayout, CancellationToken ct);
    }
}