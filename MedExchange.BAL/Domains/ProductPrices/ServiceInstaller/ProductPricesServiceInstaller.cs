namespace MedExchange.BAL.Domains.ProductPrices.ServiceInstaller
{
    public class ProductPricesServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IProductPricesRepository, ProductPricesRepository>();
            services.AddScoped<IProductPricesUnitOfWork, ProductPricesUnitOfWork>();
            services.AddScoped<IProductPricesService, ProductPricesService>();
        }
    }
}