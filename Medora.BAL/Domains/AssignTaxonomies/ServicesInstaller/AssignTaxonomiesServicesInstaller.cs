public class AssignTaxonomiesServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<AssignTaxonomiesForCreateDto>, AssignTaxonomiesForCreateDtoValidator>();
        services.AddScoped<IValidator<AssignTaxonomiesForUpdateDto>, AssignTaxonomiesForUpdateDtoValidator>();
        services.AddScoped<IAssignTaxonomiesRepository, AssignTaxonomiesRepository>();
        services.AddScoped<IAssignTaxonomiesUnitOfWork, AssignTaxonomiesUnitOfWork>();
        services.AddScoped<IAssignTaxonomyService, AssignTaxonomyService>();
    }
}