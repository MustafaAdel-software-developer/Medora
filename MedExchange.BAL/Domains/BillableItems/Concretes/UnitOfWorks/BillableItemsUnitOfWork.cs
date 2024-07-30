namespace MedExchange.BAL.Domains.BillableItem.Concretes.UnitOfWorks
{
    public class BillableItemsUnitOfWork : BaseUnitOfWork<BillableItems>, IBillableItemsUnitOfWork
    {
        private readonly IBillableItemsRepository _repository;

        public BillableItemsUnitOfWork(IBaseRepository<BillableItems> repsitory, IBillableItemsRepository repository) : base(repsitory)
        {
            _repository = repository;
        }

        public Task<List<BillableItemsForReadDto>> GetAllBillableItems(Guid entityId, SieveModel sieveModel, List<Guid>? ids, bool isExcept)
        => _repository.GetAllBillableItems(entityId, sieveModel, ids, isExcept);
    }
}