namespace MedExchange.BAL.Domains.EntityFavouritePractice.ServiceInstaller;

public class EntityFavouritePracticesServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IEntityFavouritePracticesRepository, EntityFavouritePracticesRepository>();
        services.AddScoped<IEntityFavouritePracticesUnitOfWork, EntityFavouritePracticesUnitOfWork>();
        services.AddScoped<IValidator<EntityFavouritePracticeForCreateDto>, EntityFavouritePracticeForCreateDtoValidator>();
    }
}