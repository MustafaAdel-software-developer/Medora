namespace MedExchange.BAL.Domains.OrdersTrackingNumbers.Concretes.Repositories
{
    public class OrdersTrackingNumberRepository : BaseRepository<OrdersTrackingNumber>, IOrdersTrackingNumberRepository
    {
        private static readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);


        public OrdersTrackingNumberRepository(ApplicationDbContext context) : base(context) 
        {
        }

        public async Task<OrdersTrackingNumber> GetNextTrackingNumberAsync()
        {
            await _lock.WaitAsync();
            try
            {
                var nextTrackingNumber = new OrdersTrackingNumber
                {
                    Name = "Generated Order Tracking",
                    IsDeleted = false,
                    IsEnabled = true
                };

                var added = await _table.AddAsync(nextTrackingNumber);

                return added.Entity;
            }
            finally
            {
                _lock.Release();
            }
        }
    }
}
