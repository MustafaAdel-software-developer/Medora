using Microsoft.Extensions.DependencyInjection;
using Stripe;
using MedExchange.ADP.AdapterInfrastructure;
using MedExchange.CON.ConnectorInfrastructure;

namespace MedExchange.PL.ServicesInstaller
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