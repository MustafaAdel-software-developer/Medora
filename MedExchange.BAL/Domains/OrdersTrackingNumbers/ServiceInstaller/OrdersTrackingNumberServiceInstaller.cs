namespace MedExchange.BAL.Domains.OrdersTrackingNumbers.ServiceInstaller
{
    public class OrdersTrackingNumberServiceInstaller:IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IOrdersTrackingNumberRepository, OrdersTrackingNumberRepository>();
            services.AddScoped<IOrdersTrackingNumberUnitOfWork, OrdersTrackingNumberUnitOfWork>();
        }
    }
}
