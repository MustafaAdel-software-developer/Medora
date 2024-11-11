using AutoMapper;
using MedExchange.ADP.Adapters.Contracts;
using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;
using MedExchange.CON.Connector.Contracts;
using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;
using Stripe;
using Stripe.Checkout;

namespace MedExchange.ADP.Adapters.Application
{
    public class LinkPaymentAdp : ILinkPaymentAdp
    {
        private readonly IPaymentLink _paymentLink;

        public LinkPaymentAdp(IPaymentLink paymentLink)
        {
            _paymentLink = paymentLink;
        }

        //create payment intent link adapter
        public async Task<TOutput> CreatePaymentLinkAdapter<TOutput>(BuildPaymentLink buildPaymentLink, CancellationToken ct)
        where TOutput : PaymentLinkData
        {
            var sessionLineItems = buildPaymentLink.SessionLineItems
                .Select(item => new SessionLineItemOptions
                {
                    Price = item.PriceId,
                    Quantity = item.Quantity
                })
                .ToList();
            var data = await _paymentLink.CreatePaymentLink(sessionLineItems,
                buildPaymentLink.Description,
                buildPaymentLink.SuccessUrl,
                buildPaymentLink.CancelUrl,
                buildPaymentLink.CaptureMethod,
                buildPaymentLink.Mode, ct);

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

        //retrive payment link adapter
        public async Task<TOutput> GetPaymentLinkAdapter<TOutput>(GetPaymentLink getPaymentLink, CancellationToken ct)
        where TOutput : PaymentLinkData
        {
            var data = await _paymentLink.GetPaymentLink(getPaymentLink.PaymentIntentId, ct);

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

        //expire payment link adapter
        public async Task<TOutput> ExpirePaymentLink<TOutput>(GetPaymentLink getPaymentLink, CancellationToken ct)
        where TOutput : PaymentLinkData
        {
            var data = await _paymentLink.ExpirePaymentLink(getPaymentLink.PaymentLinkId, ct);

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

        //retrive payment link line item adapter
        public async Task<TOutput> RetrieveLinkItems<TOutput>(GetPaymentLink getPaymentLink, CancellationToken ct)
                where TOutput : LineItemDataWithPrice
        {
            var data = await _paymentLink.GetPaymentLinkLineItem(getPaymentLink.PaymentLinkId, ct);

            // Configure AutoMapper to map from the data type to the output type
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<LineItem, LineItemData>()
                    .ForMember(dest => dest.PriceLineItem, opt => opt.MapFrom(src => src.Price));
                cfg.CreateMap<Price, PriceLineItemData>();
            });

            var mapper = new Mapper(config);

            // Map the data to the output type
            var lineItemDataList = mapper.Map<List<LineItemData>>(data.Data);
            var priceLineItemData = mapper.Map<PriceLineItemData>(data.Data.FirstOrDefault()?.Price);

            var productWithPriceData = Activator.CreateInstance(typeof(TOutput)) as LineItemDataWithPrice;
            productWithPriceData.LineItems = lineItemDataList;

            // Set other properties if needed

            return (TOutput)Convert.ChangeType(productWithPriceData, typeof(TOutput));
        }

        //retrieve payment link status adapter
        public async Task<TOutput?> RetrieveLinkStatus<TOutput>(GetPaymentLink getPaymentLink, CancellationToken ct)
            where TOutput : PaymentLinkData
        {
            var data = await _paymentLink.GetSessionStatus(getPaymentLink.PaymentLinkId, ct);
            if (data == null)
            {
                return null;
            }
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

        //get payment link customer email adapter
        public async Task<TOutput?> GetPaymentLinkCustomerEmail<TOutput>(RetrieveCustomerById retrieveCustomerById,
            CancellationToken ct)
            where TOutput : CustomerData
        {
            var data = await _paymentLink.GetPaymentLinkCustomerEmail(retrieveCustomerById.PaymentIntentId, ct);
            if (data == null)
            {
                return null;
            }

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