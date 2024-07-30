namespace MedExchange.BAL.Domains.BillableItem.ServiceInstaller
{
    public class BillableItemsHistoryServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IBillableItemsHistoryUnitOfWork, BillableItemsHistoryUnitOfWork>();
            services.AddScoped<IBillableItemsHistoryRepository, BillableItemsHistoryRepository>();
        }
    }
}