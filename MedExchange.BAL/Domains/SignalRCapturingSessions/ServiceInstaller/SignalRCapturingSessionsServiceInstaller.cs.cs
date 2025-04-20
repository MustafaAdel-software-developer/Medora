using MedExchange.BAL.Domains.SignalRCapturingSessions.Concretes.Services;
using MedExchange.BAL.Domains.SignalRCapturingSessions.Contracts.Services;

namespace MedExchange.BAL.Domains.SignalRCapturingSessions.ServiceInstaller
{
    public class SignalRCapturingSessionsServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ISignalRCapturingSessionsService, SignalRCapturingSessionsService>();
        }
    }
}
