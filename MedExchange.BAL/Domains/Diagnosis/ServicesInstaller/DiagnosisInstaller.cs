public class DiagnosisInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IDiagnosisRepository, DiagnosisRepository>();
        services.AddScoped<IDiagnosisUnitOfWork, DiagnosisUnitOfWork>();
    }
}