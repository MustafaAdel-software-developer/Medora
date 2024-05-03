namespace MedExchange.BAL.Domains.Team.ServicesInstaller
{
    public class TeamsServicesInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IValidator<TeamsForCreateDto>, TeamsForCreateDtoValidator>();
            services.AddScoped<IValidator<TeamsForUpdateDto>, TeamsForUpdateDtoValidator>();
            services.AddScoped<ITeamsRepository, TeamsRepository>();
            services.AddScoped<ITeamsUnitOfWork, TeamsUnitOfWork>();
            services.AddScoped<ITeamsService, TeamsService>();
        }
    }
}
