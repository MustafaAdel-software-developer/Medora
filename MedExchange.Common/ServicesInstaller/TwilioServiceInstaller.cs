namespace MedExchange.Common.ServicesInstaller
{
    public class TwilioServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            // Other service registrations...
            services.Configure<TwilioSettings>(configuration.GetSection("Twilio"));
            services.PostConfigure<TwilioSettings>(twilioSettings =>
            {
                twilioSettings.BaseUrl = configuration["BaseUrl"]; // Get from root
            });
            services.AddScoped<ITwilioSmsService, TwilioSmsService>();
            services.AddScoped<IValidator<SmsData>, SmsDataValidator>();
        }
    }
}