using MedExchange.BAL.Domains.NPI.Concretes.Services;

public class NPIsServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<NPIsForCreateDto>, NPIsForCreateDtoValidator>();
        services.AddScoped<IValidator<NPIsForUpdateDto>, NPIsForUpdateDtoValidator>();
        services.AddScoped<INPIsRepository, NPIsRepository>();
        services.AddScoped<INPIsUnitOfWork, NPIsUnitOfWork>();
        services.AddScoped<INPIsService, NPIsService>();
    }
}