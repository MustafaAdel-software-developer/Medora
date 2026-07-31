namespace Medora.BAL.Domains.OrdersTrackingNumbers.Contracts.Repositories
{
    public interface IOrdersTrackingNumberRepository: IBaseRepository<OrdersTrackingNumber>
    {
        Task<OrdersTrackingNumber> GetNextTrackingNumberAsync();
    }
}
