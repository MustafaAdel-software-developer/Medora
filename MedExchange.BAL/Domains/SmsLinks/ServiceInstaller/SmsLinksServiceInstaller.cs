namespace MedExchange.BAL.Domains.SmsLinks.ServiceInstaller
{
    public class SmsLinksServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ISmsLinksRepository, SmsLinksRepository>();
            services.AddScoped<ISmsLinksUnitOfWork, SmsLinksUnitOfWork>();
            services.AddScoped<ISmsLinksService, SmsLinksService>();
        }
    }
}