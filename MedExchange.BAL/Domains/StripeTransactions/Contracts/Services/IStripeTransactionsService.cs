using MedExchange.BAL.Domains.PaymentProcessing.Dtos;

namespace MedExchange.BAL.Domains.StripeTransactions.Contracts.Services
{
    public interface IStripeTransactionsService
    {
        Task<Common.Entities.StripeTransactions> CreateStripeTransactions(
            StripeTransactionsForCreateDto StripeTransactionsForCreateDto,
            CancellationToken ct);

        Task<Common.Entities.StripeTransactions> UpdateStripeTransactionsIdInPaymentLink(
            StripeTransactionsForUpdateDto StripeTransactionsForUpdateDto,
            CancellationToken ct);

        Task<Response> HandleStripeTransactionsSucceededEvent(CancellationToken ct);

        Task<OneOf<PaymentProcessingForReadDto, Response>> CaptureStripeTransactions(
            StripeTransactionsForUpdateLinkStatusDto intentForUpdateLinkStatusDto,
            CancellationToken ct);

        Task<OneOf<PaymentProcessingForReadDto, Response>> CancelStripeTransactions(
            StripeTransactionsForUpdateLinkStatusDto intentForUpdateLinkStatusDto,
            CancellationToken ct);

        Task<OneOf<PaymentProcessingForReadDto, Response>> RefundStripeTransactions(
            StripeTransactionsForUpdateLinkStatusDto intentForUpdateLinkStatusDto,
            decimal? RefundAmount,
            CancellationToken ct);

        Task<OneOf<PaymentProcessingForRetriveDto, Response>> GetStripeTransactionsByOrderId(Guid orderId, PaymentProcessingStatus intentStatus);

        Task<PaymentProcessingLogsForReadDto> CreatePaymentProcessingLog(
            PaymentProcessingStatus paymentProcessingStatus, Guid paymentProcessingId, string type, string notes);

        Task<Response> GetDataForSignature(Common.Entities.Orders order);
    }
}