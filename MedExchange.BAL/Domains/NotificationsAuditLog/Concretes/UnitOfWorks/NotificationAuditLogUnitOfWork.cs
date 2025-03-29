namespace MedExchange.BAL.Domains.NotificationsAuditLog.Concretes.UnitOfWorks;
public class NotificationAuditLogUnitOfWork : BaseUnitOfWork<NotificationAuditLog>, INotificationAuditLogUnitOfWork
{
    private readonly INotificationAuditLogRepository _repository;
    private readonly ApplicationDbContext _dbContext;
    public NotificationAuditLogUnitOfWork(IBaseRepository<NotificationAuditLog> repsitory, INotificationAuditLogRepository repository, ApplicationDbContext dbContext) : base(repsitory)
    {
        _repository = repository;
        _dbContext = dbContext;
    }
    public async Task LogNotificationAsync(NotificationAuditLogForCreateDto logDto)
    {
        await _repository.LogNotificationAsync(logDto);
        await SaveChangesAsync();

    }
    public Task<List<NotificationAuditLogForReadDto>> GetAllNotificationLogsAsync(SieveModel sieveModel)
        => _repository.GetAllNotificationLogsAsync(sieveModel);

    public Task<NotificationAuditLog?> GetByTwilioSmsSidAsync(string sid)
        => _repository.GetByTwilioSmsSidAsync(sid);

    public Task<int> SaveChanges() => _dbContext.SaveChangesAsync();
}