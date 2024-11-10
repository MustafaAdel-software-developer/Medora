using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;
using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;

namespace MedExchange.ADP.Adapters.Contracts
{
    public interface ILinkPaymentAdp
    {
        Task<TOutput> CreatePaymentLinkAdapter<TOutput>(BuildPaymentLink buildPaymentLink, CancellationToken ct)
        where TOutput : PaymentLinkData;

        Task<TOutput> GetPaymentLinkAdapter<TOutput>(GetPaymentLink getPaymentLink, CancellationToken ct)
                     where TOutput : PaymentLinkData;

        Task<TOutput> RetrieveLinkItems<TOutput>(GetPaymentLink getPaymentLink, CancellationToken ct)
           where TOutput : LineItemDataWithPrice;

        Task<TOutput> ExpirePaymentLink<TOutput>(GetPaymentLink getPaymentLink, CancellationToken ct)
        where TOutput : PaymentLinkData;

        Task<TOutput?> RetrieveLinkStatus<TOutput>(GetPaymentLink getPaymentLink, CancellationToken ct)
            where TOutput : PaymentLinkData;

        Task<TOutput?> GetPaymentLinkCustomerEmail<TOutput>(RetrieveCustomerById retrieveCustomerById,
            CancellationToken ct)
            where TOutput : CustomerData;
    }
}