using AutoMapper;
using MedExchange.ADP.Adapters.Contracts;
using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;
using MedExchange.CON.Connector.Contracts;

namespace MedExchange.ADP.Adapters.Application
{
    public class InternalPaymentAdp : IInternalPaymentAdp
    {
        private readonly IInternalPayment _internalPayment;

        public InternalPaymentAdp(IInternalPayment internalPayment)
        {
            _internalPayment = internalPayment;
        }

        //add payment adapter method
        public async Task<TOutput> AddPayment<TOutput>(AddInternalPayment paymentInput, CancellationToken ct)
        where TOutput : InternalPaymentData
        {
            var data = await _internalPayment.AddStripePaymentAsync(
                paymentInput.CustomerId,
                paymentInput.Amount,
                paymentInput.Currency,
                paymentInput.ReceiptEmail,
                paymentInput.Description,
                paymentInput.RedirectUrl,
                paymentInput.CaptureMethod,
                paymentInput.paymentMethodId,
                paymentInput.Name,
                paymentInput.Email,
                paymentInput.RequestKey,
                ct);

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

        //capture payment adapter method
        public async Task<TOutput> CapturePayment<TOutput>(UpdatePaymentStatus updatePaymentStatus, CancellationToken ct)
      where TOutput : CapturePaymentData
        {
            var data = await _internalPayment.CaptureStripePayment(updatePaymentStatus.IntentId, ct);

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

        //cancel payment adapter method
        public async Task<TOutput> CancelPayment<TOutput>(UpdatePaymentStatus updatePaymentStatus, CancellationToken ct)
        where TOutput : CancelPaymentData
        {
            var data = await _internalPayment.CancelStripePaymentIntent(updatePaymentStatus.IntentId, ct);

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

        //refund payment adapter method
        public async Task<TOutput> RefundPayment<TOutput>(UpdatePaymentStatus updatePaymentStatus, CancellationToken ct)
        where TOutput : RefundPaymentData
        {
            var data = await _internalPayment.RefundStripePayment(
                updatePaymentStatus.IntentId,
                updatePaymentStatus.Amount, // Pass the amount
                ct);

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

        //retrieve payment adapter method
        public async Task<TOutput> RetrievePayment<TOutput>(UpdatePaymentStatus updatePaymentStatus,
            CancellationToken ct)
            where TOutput : RetrievePaymentData
        {
            var data = await _internalPayment.GetStripePaymentIntent(updatePaymentStatus.IntentId, ct);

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