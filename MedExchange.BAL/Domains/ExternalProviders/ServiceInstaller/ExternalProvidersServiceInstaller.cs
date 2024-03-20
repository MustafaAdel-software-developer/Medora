namespace MedExchange.BAL.Domains.ExternalProviders.ServiceInstaller
{
    internal class ExternalProvidersServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IValidator<ExternalProvidersCreateDto>, ExternalProvidersCreateDtoValidator>();
            services.AddScoped<IExternalProvidersRepository, ExternalProvidersRepository>();
            services.AddScoped<IExternalProvidersUnitOfWork, ExternalProvidersUnitOfWork>();
            services.AddScoped<IExternalProvidersService,ExternalProvidersService>();
        }
    }
}