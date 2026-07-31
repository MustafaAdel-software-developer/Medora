public interface IOrdersUnitOfWork : IBaseUnitOfWork<Orders>
{
    Task<List<OrdersForReadDto>> GetOrders(Guid entityId, SieveModel sieveModel);
    Task<int> GetLastOrderTrackingNumberCounter();
    Task<long> GetLastOrderTrackingNumber();
    Task<int> GetOrdersCount(OrderStatus status, Guid entityId, int days);
    Task<decimal> GetOrdersRevenue(Guid entityId, int days);
    Task<List<TopOrderingProvidersReadDto>> GetTopOrderingProviders(Guid entityId, int days);
    Task<List<OrdersForTransactionTrackingReadDto>> GetOrders(SieveModel sieveModel);
    Task<int> GetAdminTransactionsCountByFilterQuery(SieveModel sieveModel);
    Task<List<OrdersForReadDto>> GetOrderingPracticeOrders(Guid entityId, SieveModel sieveModel);
    Task<int> GetResultedOrdersCount(List<Guid> servicesIds);
    Task<List<OrderChargeDto>> GetResultedOrdersCharge(Guid serviceId);
    Task<int> GetOrdersCountByEntityIdAndFilterQuery(SieveModel sieveModel, Guid entityId);
    Task<int> GetOrderingPracticeOrdersCountByEntityIdAndFilterQuery(SieveModel sieveModel, Guid entityId);
    Task<int> GetInProgressOrdersCountByEntityId(Guid entityId);
    Task<int> GetHoldedOrdersCountByEntityId(Guid entityId);
    Task<List<OrderNotificationsDto>> GetOrdersNotificationsByEntityId(Guid entityId);
    Task<int> GetInProgressOrders(Guid entityId, int days);
}