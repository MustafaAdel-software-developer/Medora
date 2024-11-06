public class OrderFilesRepository : BaseRepository<OrderFiles>, IOrderFilesRepository
{
    public OrderFilesRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}