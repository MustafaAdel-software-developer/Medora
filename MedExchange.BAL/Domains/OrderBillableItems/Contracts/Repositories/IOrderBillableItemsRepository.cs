namespace MedExchange.BAL.Domains.OrderBillableItem.Contracts.Repositories
{
    public interface IOrderBillableItemsRepository:IBaseRepository<OrderBillableItems>
    {
        Task<List<Service.Dtos.BillableItem>> GetBillableItemsByOrderId(Guid orderId);
        Task<List<OrderBillableItems>> GetOrderBillableItemsData(Guid orderId);
    }
}
