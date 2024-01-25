public class MedicalLicenseServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<MedicalLicenseForCreateDto>, MedicalLicenseForCreateDtoValidator>();
        services.AddScoped<IValidator<MedicalLicenseForUpdateDto>, MedicalLicenseForUpdateDtoValidator>();
        services.AddScoped<IMedicalLicenseRepository, MedicalLicenseRepository>();
        services.AddScoped<IMedicalLicenseUnitOfWork, MedicalLicenseUnitOfWork>();
    }
}