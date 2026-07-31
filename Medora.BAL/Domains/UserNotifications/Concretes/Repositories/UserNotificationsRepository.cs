public class UserNotificationsRepository : BaseRepository<UserNotifications>, IUserNotificationsRepository
{
    public UserNotificationsRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
       
    }

    public async Task<bool> IsEmailEnabled(string userId, NotificationReason notificationReason)
    {
        return await _table
             .AsNoTracking()
             .Include(enu => enu.Notifications)
             .Where(un => un.ApplicationUserId == userId && un.Notifications.Reason == notificationReason && un.Notifications.HasEmail)
             .Select(un => un.IsEmailEnabled)
             .FirstOrDefaultAsync();
    }

    public async Task<bool> IsSMSEnabled(string userId, NotificationReason notificationReason)
    {
        return await _table
            .AsNoTracking()
            .Include(enu => enu.Notifications)
            .Where(enu => enu.ApplicationUserId == userId && enu.Notifications.Reason == notificationReason && enu.Notifications.HasSMS)
            .Select(eun => eun.IsSMSEnabled)
            .FirstOrDefaultAsync();
    }
}