using MedExchange.BAL.Domains.NPI.Concretes.Services;

public class UserNotificationsServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<UserNotificationsForCreateDto>, UserNotificationsForCreateDtoValidator>();
        services.AddScoped<IValidator<UserNotificationsForUpdateDto>, UserNotificationsForUpdateDtoValidator>();
        services.AddScoped<IUserNotificationsRepository, UserNotificationsRepository>();
        services.AddScoped<IUserNotificationsUnitOfWork, UserNotificationsUnitOfWork>();
        services.AddScoped<IUserNotificationsService, UserNotificationsService>();
    }
}