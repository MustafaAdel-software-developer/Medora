namespace MedExchange.BAL.Domains.Categories.ServiceInstaller
{
    public class CategoriesServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            {
                services.AddScoped<ICategoriesService, CategoriesService>();
                services.AddScoped<ICategoriesRepository, CategoriesRepository>();
                services.AddScoped<ICategoriesUnitOfWork, CategoriesUnitOfWork>();
            }
        }
    }
}