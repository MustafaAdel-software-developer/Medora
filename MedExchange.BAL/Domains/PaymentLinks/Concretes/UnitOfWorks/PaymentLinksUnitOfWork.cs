namespace MedExchange.BAL.Domains.PaymentLinks.Concretes.UnitOfWorks
{
    public class PaymentLinksUnitOfWork : BaseUnitOfWork<Common.Entities.PaymentLinks>, IPaymentLinksUnitOfWork
    {
        private readonly IPaymentLinksRepository _repository;

        public PaymentLinksUnitOfWork(IBaseRepository<Common.Entities.PaymentLinks> repsitory, IPaymentLinksRepository repository) : base(repsitory)
        {
            _repository = repository;
        }
    }
}