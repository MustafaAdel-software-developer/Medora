public class HoursOfOperationServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IHoursOfOperationRepository, HoursOfOperationRepository>();
        services.AddScoped<IHoursOfOperationUnitOfWork, HoursOfOperationUnitOfWork>();
        services.AddScoped<IHoursOfOperationService, HoursOfOperationService>();
    }
}