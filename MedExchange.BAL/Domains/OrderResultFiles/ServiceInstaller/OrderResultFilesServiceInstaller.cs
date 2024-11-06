namespace MedExchange.BAL.Domains.Notes.ServiceInstaller
{
    public class OrderResultFilesServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IValidator<OrderResultFilesForCreateDto>, OrderResultFilesForCreateDtoValidator>();
            services.AddScoped<IValidator<OrderResultFilesForUpdateDto>, OrderResultFilesForUpdateDtoValidator>();
            services.AddScoped<IOrderFilesRepository, OrderFilesRepository>();
            services.AddScoped<IOrderFilesUnitOfWork, OrderFilesUnitOfWork>();
            services.AddScoped<IOrderFilesService, OrderFilesService>();

        }
    }
}