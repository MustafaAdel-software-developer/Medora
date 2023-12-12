namespace MedExchange.BAL.Domains.GlobalInfos.ServiceInstaller
{
    public class GlobalInfoServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IValidator<GlobalInfoCreateDto>, GlobalInfoCreateDtoValidator>();
            services.AddScoped<IValidator<GlobalInfoUpdateDto>, GlobalInfoUpdateDtoValidator>();
            services.AddScoped<IGlobalInfoService, GlobalInfoService>();
            services.AddScoped<IGlobalInfoRepository, GlobalInfoRepository>();
            services.AddScoped<IGlobalInfoUnitOfWork, GlobalInfoUnitOfWork>();
        }
    }
}
