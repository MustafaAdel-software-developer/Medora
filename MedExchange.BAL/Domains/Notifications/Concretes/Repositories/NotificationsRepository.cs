public class NotificationsRepository : BaseRepository<Notifications>, INotificationsRepository
{
    public NotificationsRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}