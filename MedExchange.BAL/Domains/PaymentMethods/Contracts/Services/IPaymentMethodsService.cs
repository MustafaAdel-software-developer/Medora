namespace MedExchange.BAL.Domains.PaymentMethods.Contracts.Services
{
    public interface IPaymentMethodsService
    {
        Task<OneOf<Response, StripeTransactionDataDto>> CreateInternalPaymentAsync(InternalPaymentForCreateDto internalPayment, CancellationToken ct);
    }
}