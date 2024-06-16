namespace MedExchange.BAL.Domains.ServiceCapabilityLocation.ServiceInstaller
{
    public class ServiceCapabilityLocationsServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IServiceCapabilityLocationsRepository, ServiceCapabilityLocationsRepository>();
            services.AddScoped<IServiceCapabilityLocationsUnitOfWork, ServiceCapabilityLocationsUnitOfWork>();
        }
    }
}
