public class EntityUserNotificationsUnitOfWork : BaseUnitOfWork<EntityUserNotifications>, IEntityUserNotificationsUnitOfWork
{
    private readonly IEntityUserNotificationsRepository _repository;

    public EntityUserNotificationsUnitOfWork(IBaseRepository<EntityUserNotifications> repsitory, IEntityUserNotificationsRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<bool> IsEmailEnabled(Guid entityUserId, NotificationReason notificationReason)
        => await _repository.IsEmailEnabled(entityUserId, notificationReason);

    public async Task<bool> IsSMSEnabled(Guid entityUserId, NotificationReason notificationReason)
        => await _repository.IsSMSEnabled(entityUserId,notificationReason);
}