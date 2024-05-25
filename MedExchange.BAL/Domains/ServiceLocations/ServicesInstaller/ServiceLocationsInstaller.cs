namespace MedExchange.BAL.Domains.ServiceLocation.ServicesInstaller;

public class ServiceLocationsInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IServiceLocationsRepository, ServiceLocationsRepository>();
        services.AddScoped<IServiceLocationsUnitOfWork, ServiceLocationsUnitOfWork>();
        services.AddScoped<IServiceLocationsService, ServiceLocationsService>();
        services.AddScoped<IValidator<ServiceLocationUpdateDto>, ServiceLocationUpdateDtoValidator>();
    }
}