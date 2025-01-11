namespace MedExchange.BAL.Domains.PaymentMethods.Concretes.UnitOfWorks
{
    public class PaymentMethodsUnitOfWork : BaseUnitOfWork<Common.Entities.PaymentMethods>,
        IPaymentMethodsUnitOfWork
    {
        private readonly IPaymentMethodsRepository _repository;

        public PaymentMethodsUnitOfWork(IBaseRepository<Common.Entities.PaymentMethods> repsitory,
            IPaymentMethodsRepository repository) : base(repsitory)
        {
            _repository = repository;
        }
    }
}