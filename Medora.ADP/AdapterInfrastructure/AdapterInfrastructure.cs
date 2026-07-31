using Microsoft.Extensions.DependencyInjection;
using Medora.ADP.Adapters.Application;
using Medora.ADP.Adapters.Contracts;

namespace Medora.ADP.AdapterInfrastructure
{
    public static class AdapterInfrastructure
    {
        public static IServiceCollection AddAdapterInfrastructure(this IServiceCollection services)
        {
            return services
           .AddScoped<IInternalPaymentAdp, InternalPaymentAdp>()
           .AddScoped<ILinkPaymentAdp, LinkPaymentAdp>()
           .AddScoped<ICustomerAdp, CustomerAdp>()
           .AddScoped<IPriceAdp, PriceAdp>()
           .AddScoped<IProductAdp, ProductAdp>()
           .AddScoped<IPayoutAdp, PayoutAdp>()
           .AddScoped<IAccountAdp, AccountAdp>();
        }
    }
}