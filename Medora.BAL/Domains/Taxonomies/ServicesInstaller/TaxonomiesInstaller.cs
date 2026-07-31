public class TaxonomiesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ITaxonomiesRepository, TaxonomiesRepository>();
        services.AddScoped<ITaxonomiesUnitOfWork, TaxonomiesUnitOfWork>();
    }
}