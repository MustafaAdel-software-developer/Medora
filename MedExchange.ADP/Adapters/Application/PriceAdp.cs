using AutoMapper;
using MedExchange.ADP.Adapters.Contracts;
using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;
using MedExchange.CON.Connector.Contracts;

namespace MedExchange.ADP.Adapters.Application
{
    public class PriceAdp : IPriceAdp
    {
        private readonly IPrice _iprice;

        public PriceAdp(IPrice iprice)
        {
            _iprice = iprice;
        }

        public async Task<TOutput> CreatePriceAdapter<TOutput>(AddStripePrice addStripePrice, CancellationToken ct)
        where TOutput : StripePriceData
        {
            var data = await _iprice.CreatePrice(addStripePrice.Currency, addStripePrice.UnitAmount, addStripePrice.Name, ct);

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

        //retrieve price adapter
        public async Task<TOutput> RetrievePriceAdapter<TOutput>(RetrieveStripePrice retrieveStripePrice, CancellationToken ct)
        where TOutput : StripePriceData
        {
            var data = await _iprice.RetrievePrice(retrieveStripePrice.PriceId, ct);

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
    }
}