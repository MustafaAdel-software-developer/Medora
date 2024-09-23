namespace MedExchange.BAL.Domains.OrderBillableItem.ServiceInstaller
{
    public class OrderBillableItemsServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IOrderBillableItemsRepository, OrderBillableItemsRepository>();
            services.AddScoped<IOrderBillableItemsUnitOfWork, OrderBillableItemsUnitOfWork>();
            services.AddScoped<IOrderBillableItemsService, OrderBillableItemsService>();
        }
    }
}
