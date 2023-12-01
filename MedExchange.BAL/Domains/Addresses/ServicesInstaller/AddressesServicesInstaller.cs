public class AddressesServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<AddressesForCreateDto>, AddressesForCreateDtoValidator>();
        services.AddScoped<IValidator<AddressesForUpdateDto>, AddressesForUpdateDtoValidator>();
        services.AddScoped<IAddressesRepository, AddressesRepository>();
        services.AddScoped<IAddressesUnitOfWork, AddressesUnitOfWork>();
    }
}