namespace MedExchange.BAL.Domains.Patients.ServiceInstaller
{
    public class PatientsServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPatientsRepository, PatientsRepository>();
            services.AddScoped<IPatientsUnitOfWork, PatientsUnitOfWorks>();
            services.AddScoped<IPatientsService, PatientsService>();
        }
    }
}