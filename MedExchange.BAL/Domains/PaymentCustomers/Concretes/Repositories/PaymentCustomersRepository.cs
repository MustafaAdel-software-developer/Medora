namespace MedExchange.BAL.Domains.PaymentCustomers.Concretes.Repositories
{
    public class PaymentCustomersRepository : BaseRepository<Common.Entities.PaymentCustomers>, IPaymentCustomersRepository
    {
        public PaymentCustomersRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<PaymentCustomersForReadDto> GetCustomerByEntityUserIdAsync(Guid entityUserId)
        {
            var getCustomerByEntityUserId = _table
                 .AsNoTracking()
                 .Where(x => x.EntityUsersId == entityUserId)
                 .Select(x => new PaymentCustomersForReadDto
                 {
                     Id = x.Id,
                     CustomerId = x.CustomerId,
                     EntityUsersId = x.EntityUsersId
                 });
            return await getCustomerByEntityUserId.FirstOrDefaultAsync();
        }
    }
}