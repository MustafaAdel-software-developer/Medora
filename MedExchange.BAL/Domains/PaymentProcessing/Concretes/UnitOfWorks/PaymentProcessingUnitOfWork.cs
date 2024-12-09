namespace MedExchange.BAL.Domains.PaymentProcessing.Concretes.UnitOfWorks
{
    public class PaymentProcessingUnitOfWork : BaseUnitOfWork<Common.Entities.PaymentProcessing>, IPaymentProcessingUnitOfWork
    {
        private readonly IPaymentProcessingRepository _repository;

        public PaymentProcessingUnitOfWork( IPaymentProcessingRepository repository) : base(repository)
        {
            _repository = repository;
        }
        public async Task<List<TransactionsForReadDto>> GetEntityTransactionsAsync(Guid entityId, SieveModel sieveModel)
            => await _repository.GetEntityTransactionsAsync(entityId, sieveModel);
        public async Task<List<RemittanceAdivePdfInitialDto>> GetTransactionsByExpressionAsync(Expression<Func<Common.Entities.PaymentProcessing, bool>> expression)
            => await _repository.GetTransactionsByExpressionAsync(expression);
        public async Task<int> GetTransactionsCountByEntityIdAndFilterQuery(SieveModel sieveModel, Guid entityId)
        => await _repository.GetTransactionsCountByEntityIdAndFilterQuery(sieveModel, entityId);

        public async Task<DateTime?> GetOrderPaymentDateByOrderId(Guid orderId)
         => await _repository.GetOrderPaymentDateByOrderId(orderId);
    }
}