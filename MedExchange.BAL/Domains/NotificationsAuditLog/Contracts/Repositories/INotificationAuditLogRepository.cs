public interface INotificationAuditLogRepository : IBaseRepository<NotificationAuditLog>
{
    Task LogNotificationAsync(NotificationAuditLogForCreateDto logDto);
    Task<List<NotificationAuditLogForReadDto>> GetAllNotificationLogsAsync(SieveModel sieveModel);
    Task<NotificationAuditLog?> GetByTwilioSmsSidAsync(string sid);

}