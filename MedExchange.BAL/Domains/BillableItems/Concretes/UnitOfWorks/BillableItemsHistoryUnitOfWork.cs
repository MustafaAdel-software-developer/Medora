namespace MedExchange.BAL.Domains.BillableItem.Concretes.UnitOfWorks
{
    public class BillableItemsHistoryUnitOfWork : BaseUnitOfWork<BillableItemsHistory>, IBillableItemsHistoryUnitOfWork
    {
        private readonly IBillableItemsHistoryRepository _repository;
        public BillableItemsHistoryUnitOfWork(IBaseRepository<BillableItemsHistory> repsitory, IBillableItemsHistoryRepository repository) : base(repsitory)
        {
            _repository = repository;
        }
    }
}