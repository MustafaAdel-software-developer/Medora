using MedExchange.BAL.Domains.NPI.Concretes.Services;

public class EntityUserNotificationsServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<EntityUserNotificationsForCreateDto>, EntityUserNotificationsForCreateDtoValidator>();
        services.AddScoped<IValidator<EntityUserNotificationsForUpdateDto>, EntityUserNotificationsForUpdateDtoValidator>();
        services.AddScoped<IEntityUserNotificationsRepository, EntityUserNotificationsRepository>();
        services.AddScoped<IEntityUserNotificationsUnitOfWork, EntityUserNotificationsUnitOfWork>();
        services.AddScoped<IEntityUserNotificationsService, EntityUserNotificationsService>();
    }
}