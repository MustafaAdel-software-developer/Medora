public class UserNotificationsUnitOfWork : BaseUnitOfWork<UserNotifications>, IUserNotificationsUnitOfWork
{
    private readonly IUserNotificationsRepository _repository;

    public UserNotificationsUnitOfWork(IBaseRepository<UserNotifications> repsitory, IUserNotificationsRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<bool> IsEmailEnabled(string userId, NotificationReason notificationReason)
        => await _repository.IsEmailEnabled(userId, notificationReason);

    public async Task<bool> IsSMSEnabled(string userId, NotificationReason notificationReason)
        => await _repository.IsSMSEnabled(userId, notificationReason);

}