namespace MedExchange.BAL.Domains.StripeTransactions.ServiceInstaller
{
    public class StripeTransactionsServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IStripeTransactionsRepository, StripeTransactionsRepository>();
            services.AddScoped<IStripeTransactionsUnitOfWork, StripeTransactionsUnitOfWork>();
            services.AddScoped<IStripeTransactionsService, StripeTransactionsService>();
            services.AddScoped<StripeSettings>();
            services.AddSingleton<RequestStateServiceDictionary>();
            services.AddScoped<HttpContextAccessor>();
        }
    }
}