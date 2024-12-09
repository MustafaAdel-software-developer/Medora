namespace MedExchange.BAL.Domains.PaymentProcessing.Contracts.Services
{
    public interface IPaymentProcessingService
    {
        Task<OneOf<List<TransactionsForReadDto>, Response>> GetEntityTransactionsAsync(Guid entityId, SieveModel sieveModel);
        Task<Response> CompleteOrderTransactionAsync(CompleteOrderTransactionForCreateDto orderTransactionForCreateDto);

        Task<List<OrdersForTransactionTrackingReadDto>> GetAllOrders(SieveModel model);
    }
}