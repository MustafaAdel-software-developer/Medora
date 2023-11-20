public class CptCodesServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ICptCodesRepository, CptCodesRepository>();
        services.AddScoped<ICptCodesUnitOfWork, CptCodesUnitOfWork>();
        services.AddScoped<ICptCodesService, CptCodesService>();
    }
}