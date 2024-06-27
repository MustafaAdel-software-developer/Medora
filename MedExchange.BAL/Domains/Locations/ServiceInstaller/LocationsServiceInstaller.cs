namespace MedExchange.BAL.Domains.Location.ServiceInstaller
{
    public class LocationsServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IValidator<LocationForCreateDto>, LocationForCreateDtoValidator>();
            services.AddScoped<IValidator<LocationForUpdateDto>, LocationForUpdateDtoValidator>();
            services.AddScoped<ILocationsRepository, LocationsRepository>();
            services.AddScoped<ILocationsUnitOfWork, LocationsUnitOfWork>();
            services.AddScoped<ILocationService, LocationService>();
        }
    }
}