namespace MedExchange.BAL.Domains.Location.ServiceInstaller
{
    public class LanguagesServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ILanguagesRepository, LanguagesRepository>();
            services.AddScoped<ILanguagesUnitOfWork, LanguagesUnitOfWork>();        }
    }
}