namespace MedExchange.DAL.ServicesInstaller
{
    public class CronJobsServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            {
                services.AddScoped<IJobService, JobService>();
            }
        }
    }
}