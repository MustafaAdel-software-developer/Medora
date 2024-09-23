namespace MedExchange.BAL.Domains.OrderBillableItem.Concretes.UnitOfWorks
{
    public class OrderBillableItemsUnitOfWork : BaseUnitOfWork<OrderBillableItems>, IOrderBillableItemsUnitOfWork
    {
        private readonly IOrderBillableItemsRepository _repository;
        public OrderBillableItemsUnitOfWork(IBaseRepository<OrderBillableItems> repsitory, IOrderBillableItemsRepository repository) : base(repsitory)
        {
            _repository = repository;
        }

        public async Task<List<Service.Dtos.BillableItem>> GetBillableItemsByOrderId(Guid orderId)
        => await _repository.GetBillableItemsByOrderId(orderId);

        public async Task<List<OrderBillableItems>> GetOrderBillableItemsData(Guid orderId)
        => await _repository.GetOrderBillableItemsData(orderId);
    }
}
