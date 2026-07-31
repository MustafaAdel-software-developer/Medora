public class ServicesServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<ServicesForUpdateDto>, ServicesForUpdateDtoValidator>();
        services.AddScoped<IValidator<ServiceWizardUpdateDto>, ServiceWizardUpdateDtoValidator>();
        services.AddScoped<IValidator<ServicesForCreateDto>, ServicesForCreateDtoValidator>();
        services.AddScoped<IValidator<ServiceLocationsForCreateDto>, ServiceLocationsForCreateDtoValidator>();
        services.AddTransient<IServicesRepository, ServicesRepository>();
        services.AddTransient<IServicesUnitOfWork, ServicesUnitOfWork>();
        services.AddTransient<IServiceService, ServiceService>();
    }
}