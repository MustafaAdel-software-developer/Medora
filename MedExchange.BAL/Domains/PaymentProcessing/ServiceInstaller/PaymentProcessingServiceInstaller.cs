namespace MedExchange.BAL.Domains.PaymentProcessing.ServiceInstaller
{
    public class PaymentProcessingServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPaymentProcessingRepository, PaymentProcessingRepository>();
            services.AddScoped<IPaymentProcessingUnitOfWork, PaymentProcessingUnitOfWork>();
            services.AddScoped<IPaymentProcessingService, Concretes.Services.PaymentProcessingService>();
        }
    }
}