namespace MedExchange.BAL.Domains.PaymentProcessing.Contracts.Repositories
{
    public interface IPaymentProcessingRepository : IBaseRepository<Common.Entities.PaymentProcessing>
    {
        Task<List<TransactionsForReadDto>> GetEntityTransactionsAsync(Guid entityId, SieveModel sieveModel);
        Task<List<RemittanceAdivePdfInitialDto>> GetTransactionsByExpressionAsync(Expression<Func<Common.Entities.PaymentProcessing, bool>> expression);
        Task<int> GetTransactionsCountByEntityIdAndFilterQuery(SieveModel sieveModel, Guid entityId);
        Task<DateTime?> GetOrderPaymentDateByOrderId(Guid orderId);
    }
}