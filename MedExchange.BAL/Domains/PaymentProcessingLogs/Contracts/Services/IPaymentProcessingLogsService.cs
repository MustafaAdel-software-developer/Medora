namespace MedExchange.BAL.Domains.PaymentProcessingLogs.Contracts.Services
{
    public interface IPaymentProcessingLogsService
    {
        Task<PaymentProcessingLogsForReadDto> InsertPaymentProcessingLogs(
            PaymentProcessingLogsForCreateDto paymentProcessingLogs);

        Task<OneOf<List<PaymentProcessingLogsForReadDto>, Response>> GetPaymentProcessingLogsByOrderId(Guid orderId);
    }
}