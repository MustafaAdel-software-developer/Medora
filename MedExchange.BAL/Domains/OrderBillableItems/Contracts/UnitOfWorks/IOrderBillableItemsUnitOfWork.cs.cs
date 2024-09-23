namespace MedExchange.BAL.Domains.OrderBillableItem.Contracts.UnitOfWorks
{
    public interface IOrderBillableItemsUnitOfWork:IBaseUnitOfWork<OrderBillableItems>
    {
        Task<List<Service.Dtos.BillableItem>> GetBillableItemsByOrderId(Guid orderId);
        Task<List<OrderBillableItems>> GetOrderBillableItemsData(Guid orderId);
    }
}
