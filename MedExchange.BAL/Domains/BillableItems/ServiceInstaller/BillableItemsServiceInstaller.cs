namespace MedExchange.BAL.Domains.BillableItem.ServiceInstaller
{
    public class BillableItemsServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IValidator<BillableItemsForCreateDto>, BillableItemsForCreateDtoValidator>();
            services.AddScoped<IValidator<BillableItemsForUpdateDto>, BillableItemsForUpdateDtoValidator>();
            services.AddScoped<IBillableItemsRepository, BillableItemsRepository>();
            services.AddScoped<IBillableItemsUnitOfWork, BillableItemsUnitOfWork>();
            services.AddScoped<IBillableItemsService, BillableItemsService>();
        }
    }
}
