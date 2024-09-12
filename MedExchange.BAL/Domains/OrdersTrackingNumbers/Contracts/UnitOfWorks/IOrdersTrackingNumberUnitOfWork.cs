namespace MedExchange.BAL.Domains.OrdersTrackingNumbers.Contracts.UnitOfWorks
{
    public interface IOrdersTrackingNumberUnitOfWork:IBaseUnitOfWork<OrdersTrackingNumber>
    {
        Task<long> GetNextOrderTrackingNumberAsync();
    }
}
