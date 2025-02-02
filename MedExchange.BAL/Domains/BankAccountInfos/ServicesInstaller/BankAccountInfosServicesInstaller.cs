namespace MedExchange.BAL.Domains.BankAccountInfo.ServicesInstaller;

public class BankAccountInfosServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<BankAccountInfosForCreateDto>, BankAccountInfosForCreateDtoValidator>();
        services.AddScoped<IValidator<BankAccountInfosForUpdateDto>, BankAccountInfosForUpdateDtoValidator>();
        services.AddScoped<IBankAccountInfosRepository, BankAccountInfosRepository>();
        services.AddScoped<IBankAccountInfosUnitOfWork, BankAccountInfosUnitOfWork>();
        services.AddScoped<IBankAccountInfosService, BankAccountInfosService>();
    }
}