namespace MedExchange.BAL.Domains.BillableItem.Contracts.Repositories
{
    public interface IBillableItemsRepository : IBaseRepository<BillableItems>
    {
        Task<List<BillableItemsForReadDto>> GetAllBillableItems(Guid entityId, SieveModel sieveModel, List<Guid>? ids,
            bool isExcept);
    }
}