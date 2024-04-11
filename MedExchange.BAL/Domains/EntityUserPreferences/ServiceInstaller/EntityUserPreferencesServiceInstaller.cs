namespace MedExchange.BAL.Domains.EntityUserPreferences.ServiceInstaller
{
    public class EntityUserPreferencesServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IEntityUserPreferencesRepository, EntityUserPreferencesRepository>();
            services.AddScoped<IEntityUserPreferencesUnitOfWork, EntityUserPreferencesUnitOfWork>();
            services.AddScoped<IEntityUserPreferencesService, EntityUserPreferencesService>();
        }
    }
}
