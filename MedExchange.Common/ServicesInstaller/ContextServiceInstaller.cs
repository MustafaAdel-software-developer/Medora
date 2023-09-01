namespace MedExchange.Common.ServicesInstaller
{
    public class ContextServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
            services.AddScoped(url =>
            {
                var actionContext = url?.GetRequiredService<IActionContextAccessor>()?.ActionContext;
                if (actionContext != null)
                {
                    var factory = url?.GetRequiredService<IUrlHelperFactory>();
                    return factory?.GetUrlHelper(actionContext);
                }
                return null;
            });
            services.AddSession(options =>
            {
                options.Cookie.Name = "MedxCookie";
                options.IdleTimeout = TimeSpan.FromMinutes(30);
            });
        }
    }
}