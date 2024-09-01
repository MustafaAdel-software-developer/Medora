namespace MedExchange.BAL.Domains.Orders.ServiceInstaller
{
    public class OrdersServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IValidator<OrdersForCreateDto>, OrdersForCreateDtoValidator>();
            services.AddScoped<IValidator<OrdersForUpdateDto>, OrdersForUpdateDtoValidator>();
            services.AddScoped<IValidator<OrderingOrderForUpdateDto>, OrderingOrderForUpdateDtoValidator>();
            services.AddScoped<IOrdersRepository, OrdersRepository>();
            services.AddScoped<IOrdersUnitOfWork, OrdersUnitOfWork>();
            services.AddScoped<IOrdersService, OrdersService>();
        }
    }
}