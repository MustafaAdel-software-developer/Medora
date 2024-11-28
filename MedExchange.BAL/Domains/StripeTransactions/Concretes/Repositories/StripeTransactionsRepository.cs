namespace MedExchange.BAL.Domains.StripeTransactions.Concretes.Repositories
{
    public class StripeTransactionsRepository : BaseRepository<Common.Entities.StripeTransactions>, IStripeTransactionsRepository
    {
        public StripeTransactionsRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}