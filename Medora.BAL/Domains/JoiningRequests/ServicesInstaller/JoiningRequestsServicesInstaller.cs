public class JoiningRequestsServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<JoiningRequestsForCreateDto>, JoiningRequestsForCreateDtoValidator>();
        services.AddScoped<IValidator<JoiningRequestsForUpdateDto>, JoiningRequestsForUpdateDtoValidator>();
        services.AddScoped<IJoiningRequestsRepository, JoiningRequestsRepository>();
        services.AddScoped<IJoiningRequestsUnitOfWork, JoiningRequestsUnitOfWork>();
        services.AddScoped<IJoiningRequestsService, JoiningRequestsService>();
    }
}