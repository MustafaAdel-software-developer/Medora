namespace MedExchange.BAL.Domains.EntitySavedService.ServiceInstaller;
public class EntitySavedServicesServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IEntitySavedServicesRepository, EntitySavedServicesRepository>();
        services.AddScoped<IEntitySavedServicesUnitOfWork, EntitySavedServicesUnitOfWork>();
        services.AddScoped<IEntitySavedServicesService, EntitySavedServicesService>();
    }
}