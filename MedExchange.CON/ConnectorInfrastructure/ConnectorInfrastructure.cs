using Microsoft.Extensions.DependencyInjection;
using MedExchange.CON.Connector.Application;
using MedExchange.CON.Connector.Contracts;
using Stripe;

namespace MedExchange.CON.ConnectorInfrastructure
{
    public static class ConnectorInfrastructure
    {
        public static IServiceCollection AddConnectorInfrastructure(this IServiceCollection services)
        {
            return services
            // services of Stripe (internally used)
           .AddScoped<CustomerService>()
           .AddScoped<ChargeService>()
           .AddScoped<TokenService>()
           .AddScoped<PaymentIntentService>()
           .AddScoped<PaymentMethodService>()
           .AddSingleton<PaymentIntentCaptureOptions>()
           .AddScoped<PriceService>()
           .AddScoped<Stripe.Checkout.SessionService>()
           .AddScoped<ProductService>()
           .AddScoped<PayoutService>()
           .AddScoped<AccountService>()
           .AddScoped<RefundService>()
            // services of Stripe (externally used)
           .AddScoped<IInternalPayment, InternalPayment>()
           .AddScoped<IProduct, Connector.Application.Product>()
           .AddScoped<IPrice, Connector.Application.Price>()
           .AddScoped<IPaymentLink, Connector.Application.PaymentLink>()
           .AddScoped<Icustomer, Connector.Application.Customer>()
           .AddScoped<IPayout, Connector.Application.Payout>()
           .AddScoped<IAccount, Connector.Application.Account>()
           .AddScoped<Connector.Contracts.IExternalAccount, Connector.Application.ExternalAccount>();
        }
    }
}