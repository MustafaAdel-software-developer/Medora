using MedExchange.BAL.Domains.Entities.Validators;

public class EntityServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<EntityForCreateDto>, EntityForCreateDtoValidator>();
        services.AddScoped<IValidator<EntityForUpdateDto>, EntityForUpdateDtoValidator>();
        services.AddTransient<IEntityRepository, EntityRepository>();
        services.AddTransient<IEntityUnitOfWork, EntityUnitOfWork>();
        services.AddTransient<IEntityService, EntityService>();
        services.AddScoped<IValidator<EntityWithAssignTaxonomiesForCreateDto>, EntityWithAssignTaxonomiesForCreateDtoValidator>();
        services.AddScoped<IValidator<EntityForDetailedUpdateDto>, EntityForDetailedUpdateDtoValidator>();
        services.AddScoped<IValidator<AllPracticesForAdminUpdateDto>, AllPracticesForAdminUpdateDtoValidator>();
        services.AddScoped<IValidator<AllPracticesForAdminUpdateAllDto>, AllPracticesForAdminUpdateAllDtoValidator>();
        services.AddScoped<IValidator<EntityOrdersSettingsDto>, EntityOrdersSettingsDtoValidator>();
    }
}