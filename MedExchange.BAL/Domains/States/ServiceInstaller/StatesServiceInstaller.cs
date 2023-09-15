public class StatesServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IStatesRepository, StatesRepository>();
        services.AddScoped<IStatesUnitOfWork, StatesUnitOfWork>();
    }
}