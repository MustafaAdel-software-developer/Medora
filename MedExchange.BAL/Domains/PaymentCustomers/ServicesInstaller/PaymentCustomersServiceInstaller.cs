namespace MedExchange.BAL.Domains.PaymentCustomers.ServicesInstaller
{
    public class PaymentCustomersServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPaymentCustomersService, PaymentCustomersService>();
            services.AddScoped<IPaymentCustomersRepository, PaymentCustomersRepository>();
            services.AddScoped<IPaymentCustomersUnitOfWork, PaymentCustomersUnitOfWork>();
        }
    }
}