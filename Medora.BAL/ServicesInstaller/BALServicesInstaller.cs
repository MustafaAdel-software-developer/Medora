using System.Reflection;

namespace Medora.BAL.ServicesInstaller
{
    public class BALServicesInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ISieveProcessor, ApplicationSieveProcessor>();
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddDataProtection();
        }
    }
}