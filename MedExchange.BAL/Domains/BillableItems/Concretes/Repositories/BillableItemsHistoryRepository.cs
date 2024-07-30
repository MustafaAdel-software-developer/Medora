namespace MedExchange.BAL.Domains.BillableItem.Concretes.Repositories
{
    public class BillableItemsHistoryRepository : BaseRepository<BillableItemsHistory>, IBillableItemsHistoryRepository
    {
        public BillableItemsHistoryRepository(ApplicationDbContext dbContext) : base(dbContext) { }
    }
}