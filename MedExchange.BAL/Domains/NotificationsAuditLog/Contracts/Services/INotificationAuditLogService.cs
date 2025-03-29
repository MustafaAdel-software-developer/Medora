namespace MedExchange.BAL.Domains.NotificationsAuditLog.Contracts.Services
{
    public interface INotificationAuditLogService
    {
        Task<OneOf<List<NotificationAuditLogForReadDto>, Response>> GetAllLogsAsync(SieveModel sieveModel);
        Task<Response> DeleteNotificationAuditLog(Guid Id);
    }
}
