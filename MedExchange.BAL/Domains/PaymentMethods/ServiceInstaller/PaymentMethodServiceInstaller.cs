namespace MedExchange.BAL.Domains.PaymentMethods.ServiceInstaller
{
    internal class PaymentMethodServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPaymentMethodsService, PaymentMethodsService>();
            services.AddScoped<IPaymentMethodsRepository, PaymentMethodsRepository>();
            services.AddScoped<IPaymentMethodsUnitOfWork, PaymentMethodsUnitOfWork>();
            services.AddScoped<IValidator<InternalPaymentForCreateDto>, InternalPaymentForCreateDtoValidator>();
        }
    }
}