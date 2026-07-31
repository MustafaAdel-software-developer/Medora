public class EntityUserServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<EntityUserForCreateDto>, EntityUserForCreateDtoValidator>();
        services.AddScoped<IValidator<EntityUserForUpdateDto>, EntityUserForUpdateDtoValidator>();
        services.AddScoped<IValidator<EntityUserRoleForUpdateDto>, EntityUserRoleForUpdateDtoValidator>();
        services.AddScoped<IEntityUserRepository, EntityUserRepository>();
        services.AddScoped<IEntityUserUnitOfWorks, EntityUserUnitOfWork>();
        services.AddScoped<IEntityUserService, EntityUserService>();
        services.AddScoped<IValidator<EntityUserWithAssignTaxonomiesForCreateDto>, EntityUserWithAssignTaxonomiesForCreateDtoValidator>();
    }
}