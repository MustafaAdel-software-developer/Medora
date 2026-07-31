using Microsoft.Extensions.DependencyInjection;
using Stripe;
using Medora.ADP.AdapterInfrastructure;
using Medora.CON.ConnectorInfrastructure;

namespace Medora.PL.ServicesInstaller
{
    public class StripeServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<StripeSettings>(configuration.GetSection("StripeSettings"));
            services.AddAdapterInfrastructure();
            services.AddConnectorInfrastructure();
        }
    }
}