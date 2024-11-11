using AutoMapper;
using MedExchange.ADP.Adapters.Contracts;
using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;
using MedExchange.CON.Connector.Contracts;
using Stripe;

namespace MedExchange.ADP.Adapters.Application
{
    internal class PayoutAdp : IPayoutAdp
    {
        private readonly IPayout _payout;

        public PayoutAdp(IPayout payout)
        {
            _payout = payout;
        }

        //create payout to debit card or bank account Adapter
        public async Task<TOutput> CreatePayoutAdapter<TOutput>(AddPayout addPayout, CancellationToken ct)
        where TOutput : AddPayoutData
        {
            var data = await _payout.CreatePayoutToDebitCard(addPayout.Amount, addPayout.Currency, addPayout.DestenationId, ct);

            // Configure AutoMapper to map from the data type to the output type
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap(data.GetType(), typeof(TOutput));
            });

            // Create a mapper instance
            var mapper = new Mapper(config);

            // Map the data to the output type
            var output = mapper.Map<TOutput>(data);

            return output;
        }

        //create payout to debit card or bank account Adapter Test
        public async Task<Payout> CreatePayoutAdapterTest(AddPayout addPayout, CancellationToken ct)

        {
            var data = _payout.CreatePayoutToDebitCard(addPayout.Amount, addPayout.Currency, addPayout.DestenationId, ct);
            return await data;
        }
    }
}