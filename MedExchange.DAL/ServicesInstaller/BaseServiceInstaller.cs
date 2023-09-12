namespace MedExchange.DAL.ServicesInstaller
{
    public class BaseServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped(typeof(IBaseUnitOfWork<>), typeof(BaseUnitOfWork<>));
        }
    }
}