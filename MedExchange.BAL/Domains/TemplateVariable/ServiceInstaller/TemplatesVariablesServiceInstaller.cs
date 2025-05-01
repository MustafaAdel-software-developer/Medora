namespace MedExchange.BAL.Domains.TemplateVariable.ServiceInstaller
{
    public class TemplatesVariablesServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ITemplateVariablesRepository, TemplateVariablesRepository>();
            services.AddScoped<ITemplateVariablesUnitOfWork, TemplateVariablesUnitOfWork>();
            services.AddScoped<ITemplateVariablesService, TemplateVariablesService>();
        }
    }
}
