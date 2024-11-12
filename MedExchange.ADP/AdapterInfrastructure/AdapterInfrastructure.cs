using Microsoft.Extensions.DependencyInjection;
using MedExchange.ADP.Adapters.Application;
using MedExchange.ADP.Adapters.Contracts;

namespace MedExchange.ADP.AdapterInfrastructure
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