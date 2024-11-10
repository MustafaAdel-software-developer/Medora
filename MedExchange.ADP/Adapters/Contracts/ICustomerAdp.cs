using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;
using MedExchange.ADP.Models.OutputDtos;

namespace MedExchange.ADP.Adapters.Contracts
{
    public interface ICustomerAdp
    {
        Task<TOutput> CreateCustomerAdapter<TOutput>(AddStripeCustomer addStripeCustomer, CancellationToken ct)
        where TOutput : StripeCustomerFullData;

        Task<TOutput> AttachPaymentMethodToCustomerAdapter<TOutput>(AttachCardToCustomer attachCardToCustomer, CancellationToken ct)
                where TOutput : PaymentMethodDataWithCard;

        Task<TOutput> UpdatePaymentMethodAdapter<TOutput>(UpdatePaymentMethod updatePaymentMethod, CancellationToken ct)
            where TOutput : PaymentMethodDataWithCard;

        Task<TOutput> RetrievePaymentMethodAdapter<TOutput>(RetriveOrModifyPaymentMethod retrievePaymentMethod,
            CancellationToken ct)
            where TOutput : PaymentMethodDataWithCard;

        Task<TOutput> DeletePaymentMethodAdapter<TOutput>(
            RetriveOrModifyPaymentMethod retrievePaymentMethod, CancellationToken ct)
            where TOutput : PaymentMethodDataWithCard;

        Task<List<TOutput>> RetrieveCustomerPaymentMethodsAdapter<TOutput>(
            GetCustomerPaymentMethods getCustomerPaymentMethods, CancellationToken ct)
            where TOutput : PaymentMethodDataWithCard;
    }
}