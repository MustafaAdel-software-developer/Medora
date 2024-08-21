namespace MedExchange.BAL.Domains.EntityDocument.ServiceInstaller
{
    public class EntityDocumentsServiceInsatller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IEntityDocumentsRepository, EntityDocumentsRepository>();
            services.AddScoped<IEntityDocumentsUnitOfWork, EntityDocumentsUnitOfWork>();
            services.AddScoped<IEntityDocumentsService, EntityDocumentsService>();
            services.AddScoped<IValidator<EntityDocumentsForCreateDto>, EntityDocumentsForCreateDtoValidator>();
            services.AddScoped<IValidator<EntityDocumentsForUpdateDto>, EntityDocumentsForUpdateDtoValidator>();
        }
    }
}
