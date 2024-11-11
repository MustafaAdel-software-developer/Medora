using AutoMapper;
using MedExchange.ADP.Adapters.Contracts;
using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;
using MedExchange.CON.Connector.Contracts;
using MedExchange.ADP.Models.OutputDtos;
using Stripe;

namespace MedExchange.ADP.Adapters.Application
{
    public class CustomerAdp : ICustomerAdp
    {
        private readonly Icustomer _icustomer;

        public CustomerAdp(Icustomer icustomer)
        {
            _icustomer = icustomer;
        }

        public async Task<TOutput> CreateCustomerAdapter<TOutput>(AddStripeCustomer addStripeCustomer, CancellationToken ct)
        where TOutput : StripeCustomerFullData
        {
            var data = await _icustomer.AddStripeCustomerAsync(
                addStripeCustomer.Name,
                addStripeCustomer.CardNumber,
                addStripeCustomer.ExpiryYear,
                addStripeCustomer.ExpiryMonth,
                addStripeCustomer.Cvc,
                addStripeCustomer.Email,
                addStripeCustomer.type,
                ct);

            // Configure AutoMapper to map from the data type to the output type
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Customer, StripeCustomerData>();
                cfg.CreateMap<PaymentMethod, PaymentMethodData>();
            });

            // Create a mapper instance
            var mapper = new Mapper(config);
            var customerData = mapper.Map<StripeCustomerData>(data.Customer);
            var paymentMethodData = mapper.Map<PaymentMethodData>(data.PaymentMethod);
            // Map the data to the output type
            var combinedData = new StripeCustomerFullData
            {
                CustomerData = customerData,
                paymentMethodData = paymentMethodData
            };

            return (TOutput)combinedData;
        }

        //attach payment method to customer adapter
        public async Task<TOutput> AttachPaymentMethodToCustomerAdapter<TOutput>(AttachCardToCustomer attachCardToCustomer, CancellationToken ct)
        where TOutput : PaymentMethodDataWithCard
        {
            var data = await _icustomer.AttachNewCardToUser(
                               attachCardToCustomer.CustomerId,
                                              attachCardToCustomer.CardNumber,
                                              attachCardToCustomer.ExpiryYear,
                                              attachCardToCustomer.ExpiryMonth,
                                              attachCardToCustomer.Cvc,
                                              attachCardToCustomer.type,
                                                             ct);

            // Configure AutoMapper to map from the data type to the output type
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<PaymentMethodCard, PaymentMethodCardData>();
                cfg.CreateMap<PaymentMethod, PaymentMethodData>();
            });
            // Create a mapper instance
            var mapper = new Mapper(config);

            // Assuming 'product' is of type Product and 'price' is of type Price
            var cardData = mapper.Map<PaymentMethodCardData>(data.Card);
            var paymentMethodData = mapper.Map<PaymentMethodData>(data);

            var combinedData = new PaymentMethodDataWithCard
            {
                Card = cardData,
                PaymentMethod = paymentMethodData
            };
            return (TOutput)combinedData;
        }

        //update payment method adapter
        public async Task<TOutput> UpdatePaymentMethodAdapter<TOutput>(UpdatePaymentMethod updatePaymentMethod, CancellationToken ct)
        where TOutput : PaymentMethodDataWithCard
        {
            var data = await _icustomer.UpdateCustomerPaymentMethod(
                                              updatePaymentMethod.PaymentMethodId,
                                              updatePaymentMethod.CardNumber,
                                              updatePaymentMethod.ExpiryYear,
                                              updatePaymentMethod.ExpiryMonth,
                                              updatePaymentMethod.Cvc,
                                              ct);

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<PaymentMethodCard, PaymentMethodCardData>();
                cfg.CreateMap<PaymentMethod, PaymentMethodData>();
            });
            // Create a mapper instance
            var mapper = new Mapper(config);

            // Assuming 'product' is of type Product and 'price' is of type Price
            var cardData = mapper.Map<PaymentMethodCardData>(data.Card);
            var paymentMethodData = mapper.Map<PaymentMethodData>(data);

            var combinedData = new PaymentMethodDataWithCard
            {
                Card = cardData,
                PaymentMethod = paymentMethodData
            };
            return (TOutput)combinedData;
        }

        //retrive payment method adapter
        public async Task<TOutput> RetrievePaymentMethodAdapter<TOutput>(RetriveOrModifyPaymentMethod retrievePaymentMethod, CancellationToken ct)
            where TOutput : PaymentMethodDataWithCard
        {
            var data = await _icustomer.RetrieveCustomerPaymentMethod(
                                                             retrievePaymentMethod.PaymentMethodId,
                                                                                                          ct);

            // Configure AutoMapper to map from the data type to the output type
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<PaymentMethodCard, PaymentMethodCardData>();
                cfg.CreateMap<PaymentMethod, PaymentMethodData>();
            });
            // Create a mapper instance
            var mapper = new Mapper(config);

            // Assuming 'product' is of type Product and 'price' is of type Price
            var cardData = mapper.Map<PaymentMethodCardData>(data.Card);
            var paymentMethodData = mapper.Map<PaymentMethodData>(data);

            var combinedData = new PaymentMethodDataWithCard
            {
                Card = cardData,
                PaymentMethod = paymentMethodData
            };
            return (TOutput)combinedData;
        }

        //delete payment method adapter
        public async Task<TOutput> DeletePaymentMethodAdapter<TOutput>(
            RetriveOrModifyPaymentMethod retrievePaymentMethod, CancellationToken ct)
            where TOutput : PaymentMethodDataWithCard
        {
            var data = await _icustomer.DeleteCustomerPaymentMethod(
                                                                            retrievePaymentMethod.PaymentMethodId,
                                                                                                                                                                                     ct);

            // Configure AutoMapper to map from the data type to the output type
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<PaymentMethodCard, PaymentMethodCardData>();
                cfg.CreateMap<PaymentMethod, PaymentMethodData>();
            });
            // Create a mapper instance
            var mapper = new Mapper(config);

            // Assuming 'product' is of type Product and 'price' is of type Price
            var cardData = mapper.Map<PaymentMethodCardData>(data.Card);
            var paymentMethodData = mapper.Map<PaymentMethodData>(data);

            var combinedData = new PaymentMethodDataWithCard
            {
                Card = cardData,
                PaymentMethod = paymentMethodData
            };
            return (TOutput)combinedData;
        }

        //retrive customer payment methods adapter
        public async Task<List<TOutput>> RetrieveCustomerPaymentMethodsAdapter<TOutput>(
            GetCustomerPaymentMethods getCustomerPaymentMethods, CancellationToken ct)
            where TOutput : PaymentMethodDataWithCard
        {
            var data = await _icustomer.ListCustomerPaymentMethods(
                getCustomerPaymentMethods.CustomerId,
                getCustomerPaymentMethods.Type,
                ct
                );
            // Configure AutoMapper to map from the data type to the output type
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<PaymentMethodCard, PaymentMethodCardData>();
                cfg.CreateMap<PaymentMethod, PaymentMethodData>();
            });
            // Create a mapper instance
            var mapper = new Mapper(config);

            // Assuming 'product' is of type Product and 'price' is of type Price
            var cardData = mapper.Map<List<PaymentMethodCardData>>(data.Card);
            var paymentMethodData = mapper.Map<List<PaymentMethodData>>(data.PaymentMethod);

            var combinedData = Enumerable.Range(0, Math.Min(cardData.Count, paymentMethodData.Count))
                .Select(i => new PaymentMethodDataWithCard
                {
                    Card = cardData[i],
                    PaymentMethod = paymentMethodData[i]
                }).ToList();

            // Convert the list to the specified output type
            return combinedData.Cast<TOutput>().ToList();
        }
    }
}