namespace MedExchange.BAL.Domains.PaymentProcessingLogs.Concretes.UnitOfWorks
{
    public class PaymentProcessingLogsUnitOfWork : BaseUnitOfWork<Common.Entities.PaymentProcessingLogs>,
        IPaymentProcessingLogsUnitOfWork
    {
        private readonly IPaymentProcessingRepository _repository;

        public PaymentProcessingLogsUnitOfWork(IBaseRepository<Common.Entities.PaymentProcessingLogs> repsitory,
            IPaymentProcessingRepository repository) : base(repsitory)
        {
            _repository = repository;
        }
    }
}