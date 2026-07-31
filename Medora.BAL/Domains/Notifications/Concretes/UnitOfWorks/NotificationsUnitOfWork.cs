public class NotificationsUnitOfWork : BaseUnitOfWork<Notifications>, INotificationsUnitOfWork
{
    private readonly INotificationsRepository _repository;

    public NotificationsUnitOfWork(IBaseRepository<Notifications> repsitory, INotificationsRepository repository) : base(repsitory)
    {
        _repository = repository;
    }
}