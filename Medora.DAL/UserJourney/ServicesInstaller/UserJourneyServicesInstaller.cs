
public class UserJourneyServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<UserJourneyForCreateDto>, UserJourneyForCreateDtoValidator>();
        services.AddScoped<IValidator<UserJourneyForUpdateDto>, UserJourneyForUpdateDtoValidator>();
        services.AddScoped<IUserJourneyRepository, UserJourneyRepository>();
        services.AddScoped<IUserJourneyUnitOfWork, UserJourneyUnitOfWork>();
        services.AddScoped<IUserJourneyService, UserJourneyService>();
    }
}