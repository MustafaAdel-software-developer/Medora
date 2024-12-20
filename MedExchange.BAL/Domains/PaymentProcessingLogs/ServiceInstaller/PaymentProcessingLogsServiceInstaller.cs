namespace MedExchange.BAL.Domains.PaymentProcessingLogs.ServiceInstaller
{
    public class PaymentProcessingLogsServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPaymentProcessingLogsRepository, PaymentProcessingLogsRepository>();
            services.AddScoped<IPaymentProcessingLogsUnitOfWork, PaymentProcessingLogsUnitOfWork>();
            services.AddScoped<IPaymentProcessingLogsService, PaymentProcessingLogsService>();
        }
    }
}