namespace MedExchange.BAL.Domains.ServiceCapabilities.ServiceInstaller
{
    public class ServiceCapabilitiesServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IServiceCapabilitiesRepository, ServiceCapabilitiesRepository>();
            services.AddScoped<IServiceCapabilitiesUnitOfWork, ServiceCapabilitiesUnitOfWork>();
            services.AddScoped<IServiceCapabilitiesService, ServiceCapabilitiesService>();
        }
    }
}
