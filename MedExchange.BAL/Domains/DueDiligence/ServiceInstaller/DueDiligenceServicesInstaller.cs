public class DueDiligenceServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IDueDiligenceRepository, DueDiligenceRepository>();
        services.AddScoped<IDueDiligenceUnitOfWork, DueDiligenceUnitOfWork>();
        services.AddScoped<IDueDiligenceService, DueDiligenceService>();
    }
}