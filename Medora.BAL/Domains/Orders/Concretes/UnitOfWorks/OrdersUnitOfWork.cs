public class OrdersUnitOfWork : BaseUnitOfWork<Orders>, IOrdersUnitOfWork
{
    private readonly IOrdersRepository _repository;

    public OrdersUnitOfWork(IBaseRepository<Orders> repsitory, IOrdersRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<int> GetOrdersCount(OrderStatus status, Guid entityId, int days)
    {
        return await _repository.GetOrdersCount(status, entityId, days);
    }

    public async Task<List<OrdersForReadDto>> GetOrders(Guid entityId, SieveModel sieveModel)
    {
        return await _repository.GetOrders(entityId, sieveModel);
    }

    public async Task<List<TopOrderingProvidersReadDto>> GetTopOrderingProviders(Guid entityId, int days)
    {
        return await _repository.GetTopOrderingProviders(entityId, days);
    }

    public async Task<decimal> GetOrdersRevenue(Guid entityId, int days)
    {
        return await _repository.GetOrdersRevenue(entityId, days);
    }

    public async Task<List<OrdersForTransactionTrackingReadDto>> GetOrders(SieveModel sieveModel)
    {
        return await _repository.GetOrders(sieveModel);
    }

    public Task<int> GetResultedOrdersCount(List<Guid> servicesIds)
    => _repository.GetResultedOrdersCount(servicesIds);

    public Task<List<OrderChargeDto>> GetResultedOrdersCharge(Guid serviceId)
    => _repository.GetResultedOrdersCharge(serviceId);
    public async Task<int> GetOrdersCountByEntityIdAndFilterQuery(SieveModel sieveModel, Guid entityId)
        => await _repository.GetOrdersCountByEntityIdAndFilterQuery(sieveModel, entityId);

    public Task<int> GetInProgressOrdersCountByEntityId(Guid entityId)
    => _repository.GetInProgressOrdersCountByEntityId(entityId);

    public Task<int> GetHoldedOrdersCountByEntityId(Guid entityId)
    => _repository.GetHoldedOrdersCountByEntityId(entityId);

    public async Task<List<OrdersForReadDto>> GetOrderingPracticeOrders(Guid entityId, SieveModel sieveModel)
    => await _repository.GetOrderingPracticeOrders(entityId, sieveModel);

    public async Task<int> GetOrderingPracticeOrdersCountByEntityIdAndFilterQuery(SieveModel sieveModel, Guid entityId)
    => await _repository.GetOrderingPracticeOrdersCountByEntityIdAndFilterQuery(sieveModel, entityId);

    public async Task<List<OrderNotificationsDto>> GetOrdersNotificationsByEntityId(Guid entityId)
    => await _repository.GetOrdersNotificationsByEntityId(entityId);

    public async Task<int> GetLastOrderTrackingNumberCounter()
    => await _repository.GetLastOrderTrackingNumberCounter();

    public async Task<long> GetLastOrderTrackingNumber()
    => await _repository.GetLastOrderTrackingNumber();

    public async Task<int> GetAdminTransactionsCountByFilterQuery(SieveModel sieveModel)
    => await _repository.GetAdminTransactionsCountByFilterQuery(sieveModel);

    public async Task<int> GetInProgressOrders(Guid entityId, int days)
   => await _repository.GetInProgressOrders(entityId, days);
}