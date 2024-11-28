namespace MedExchange.BAL.Domains.StripeTransactions.Concretes.UnitOfWork
{
    internal class StripeTransactionsUnitOfWork : BaseUnitOfWork<Common.Entities.StripeTransactions>, IStripeTransactionsUnitOfWork
    {
        private readonly IStripeTransactionsRepository _repository;

        public StripeTransactionsUnitOfWork(IBaseRepository<Common.Entities.StripeTransactions> repsitory,
            IStripeTransactionsRepository repository) : base(repsitory)
        {
            _repository = repository;
        }
    }
}