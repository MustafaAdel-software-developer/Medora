public class EntityUserNotificationsRepository : BaseRepository<EntityUserNotifications>, IEntityUserNotificationsRepository
{
    public EntityUserNotificationsRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<bool> IsEmailEnabled(Guid entityUserId, NotificationReason notificationReason)
    {
       return await _table
            .AsNoTracking()
            .Include(eun => eun.Notifications)
            .Where(eun => eun.EntityUserId == entityUserId && eun.Notifications.Reason == notificationReason && eun.Notifications.HasEmail)
            .Select(eun => eun.IsEmailEnabled)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> IsSMSEnabled(Guid entityUserId, NotificationReason notificationReason)
    {
        return await _table
            .AsNoTracking()
            .Include(eun => eun.Notifications)
            .Where(eun => eun.EntityUserId == entityUserId && eun.Notifications.Reason == notificationReason && eun.Notifications.HasSMS)
            .Select(eun => eun.IsSMSEnabled)
            .FirstOrDefaultAsync();
    }
}