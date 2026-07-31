public class CardInfosServiceInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<CardInfosForCreateDto>, CardInfosForCreateDtoValidator>();
        services.AddScoped<ICardInfosRepository, CardInfosRepository>();
        services.AddScoped<ICardInfosUnitOfWork, CardInfosUnitOfWork>();
        services.AddScoped<ICardInfosService, CardInfosService>();
    }
}