namespace MedExchange.BAL.Domains.SmsLinks.Concretes.Repositories
{
    public class SmsLinksRepository : BaseRepository<Common.Entities.SmsLinks>, ISmsLinksRepository
    {
        public SmsLinksRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}