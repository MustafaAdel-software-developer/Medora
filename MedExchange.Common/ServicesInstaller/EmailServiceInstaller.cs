using MedExchange.Common.Concretes.Services.EmailService;

public class EmailServiceInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<IdentityOptions>(
            opts => opts.SignIn.RequireConfirmedEmail = true
            );
        services.AddTransient<IEmailService, EmailService>();
        var emailConfig = configuration.GetSection("EmailConfiguration").Get<EmailConfiguration>();
        services.AddSingleton(emailConfig);
        services.AddHttpContextAccessor();
    }
}