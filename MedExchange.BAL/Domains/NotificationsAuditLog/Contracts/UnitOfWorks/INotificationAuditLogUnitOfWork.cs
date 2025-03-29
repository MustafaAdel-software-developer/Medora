namespace MedExchange.BAL.Domains.NotificationsAuditLog.Contracts.UnitOfWorks;
public interface INotificationAuditLogUnitOfWork : IBaseUnitOfWork<NotificationAuditLog>
{
    Task LogNotificationAsync(NotificationAuditLogForCreateDto logDto);
    Task<List<NotificationAuditLogForReadDto>> GetAllNotificationLogsAsync(SieveModel sieveModel);
    Task<NotificationAuditLog?> GetByTwilioSmsSidAsync(string sid);
    Task<int> SaveChanges();
}