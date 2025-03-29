public class NotificationAuditLogServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<INotificationAuditLogRepository, NotificationAuditLogRepository>();
        services.AddScoped<INotificationAuditLogUnitOfWork, NotificationAuditLogUnitOfWork>();
        services.AddScoped<INotificationAuditLogService, NotificationAuditLogService>();
    }
}