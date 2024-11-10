using MedExchange.ADP.Models.InputDtos;
using MedExchange.ADP.Models.OutputDtos;

namespace MedExchange.ADP.Adapters.Contracts
{
    public interface IInternalPaymentAdp
    {
        Task<TOutput> AddPayment<TOutput>(AddInternalPayment paymentInput, CancellationToken ct)
        where TOutput : InternalPaymentData;

        Task<TOutput> CapturePayment<TOutput>(UpdatePaymentStatus updatePaymentStatus, CancellationToken ct)
        where TOutput : CapturePaymentData;

        Task<TOutput> CancelPayment<TOutput>(UpdatePaymentStatus updatePaymentStatus, CancellationToken ct)
        where TOutput : CancelPaymentData;

        Task<TOutput> RefundPayment<TOutput>(UpdatePaymentStatus updatePaymentStatus, CancellationToken ct)
        where TOutput : RefundPaymentData;

        Task<TOutput> RetrievePayment<TOutput>(UpdatePaymentStatus updatePaymentStatus,
            CancellationToken ct)
            where TOutput : RetrievePaymentData;
    }
}