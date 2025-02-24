using MedExchange.BAL.Domains.NPI.Concretes.Services;

public class NotificationsServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<NotificationsForCreateDto>, NotificationsForCreateDtoValidator>();
        services.AddScoped<IValidator<NotificationsForUpdateDto>, NotificationsForUpdateDtoValidator>();
        services.AddScoped<INotificationsRepository, NotificationsRepository>();
        services.AddScoped<INotificationsUnitOfWork, NotificationsUnitOfWork>();
        services.AddScoped<INotificationsService, NotificationsService>();
    }
}