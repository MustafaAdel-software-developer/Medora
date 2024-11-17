namespace MedExchange.BAL.Domains.PaymentLinks.Contracts.Services
{
    public interface IPaymentLinkService
    {
        Task<OneOf<SendLinkDataForReadDto, Response>> CreatePaymentLink(PaymentLinkForCreateDto paymentLinkForCreate,
            CancellationToken ct);

        Task<OneOf<OrderPaymentLinkDataReadDto, Response>> RegeneratePaymentLink(
            StripeTransactionsForUpdateLinkStatusDto intentForRegenerateLinkDto,
            CancellationToken ct);

        Task<Response> SendPaymentLink(Guid orderId, SendPaymentLinkDto dto);

        Task<OneOf<string, Response>> Checkout(Guid id);

        Task<OneOf<OrderPaymentLinkDataReadDto, Response>> GetOrderPaymentLinkData(Guid orderId);

        Task<OneOf<PaymentLinkData, Response>> GetPaymentLinkData(string sessionId, CancellationToken ct);

        Task<OneOf<Response, StripeTransactionDataDto>> GetReceiptTask(Guid id);
    }
}