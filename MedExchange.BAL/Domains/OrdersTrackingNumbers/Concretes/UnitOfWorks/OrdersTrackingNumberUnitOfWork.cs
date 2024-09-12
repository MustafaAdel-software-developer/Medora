namespace MedExchange.BAL.Domains.OrdersTrackingNumbers.Concretes.UnitOfWorks
{
    public class OrdersTrackingNumberUnitOfWork : BaseUnitOfWork<OrdersTrackingNumber>, IOrdersTrackingNumberUnitOfWork
    {
        private readonly IOrdersTrackingNumberRepository _repository;

        public OrdersTrackingNumberUnitOfWork(IBaseRepository<OrdersTrackingNumber> repsitory, IOrdersTrackingNumberRepository repository) : base(repository)
        {
            _repository = repository;
        }
        public async Task<long> GetNextOrderTrackingNumberAsync()
        {
            var NextOrderTrackingNumber = await _repository.GetNextTrackingNumberAsync();
            
            await SaveChangesAsync();
            
            return NextOrderTrackingNumber.OrderTrackingNumberId;
        }
    }
}
