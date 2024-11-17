namespace MedExchange.BAL.Domains.PaymentLinks.ServiceInstaller
{
    public class PaymentLinkServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IValidator<SendPaymentLinkByEmailDto>, SendPaymentLinkByEmailDtoValidator>();
            services.AddScoped<IValidator<SmsData>, SmsDataValidator>();
            services.AddScoped<IValidator<SendPaymentLinkDto>, SendPaymentLinkDtoValidator>();
            services.AddScoped<IPaymentLinksRepository, PaymentLinksRepository>();
            services.AddScoped<IPaymentLinksUnitOfWork, PaymentLinksUnitOfWork>();
            services.AddScoped<IPaymentLinkService, Concretes.Services.PaymentLinkService>();
        }
    }
}