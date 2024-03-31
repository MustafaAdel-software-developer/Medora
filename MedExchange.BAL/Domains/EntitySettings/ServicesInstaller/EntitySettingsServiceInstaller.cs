namespace MedExchange.BAL.Domains.EntitySettings.ServicesInstaller
{
    public class EntitySettingsServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IEntitySettingsRepository, EntitySettingsRepository>();
            services.AddScoped<IEntitySettingsUnitOfWork, EntitySettingsUnitOfWork>();
            services.AddScoped<IEntitySettingsService, EntitySettingsService>();
            services.AddScoped<IValidator<GlobalPracticeLimitForCreateOrUpdateDto>, EntitySettingsForCreateOrUpdateDtoValidator>();
        }
    }
}