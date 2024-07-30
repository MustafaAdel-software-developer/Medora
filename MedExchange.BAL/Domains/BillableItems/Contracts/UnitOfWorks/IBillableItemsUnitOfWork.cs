namespace MedExchange.BAL.Domains.BillableItem.Contracts.UnitOfWorks
{
    public interface IBillableItemsUnitOfWork : IBaseUnitOfWork<BillableItems>
    {
        Task<List<BillableItemsForReadDto>> GetAllBillableItems(Guid entityId, SieveModel sieveModel, List<Guid>? ids,
            bool isExcept);
    }
}