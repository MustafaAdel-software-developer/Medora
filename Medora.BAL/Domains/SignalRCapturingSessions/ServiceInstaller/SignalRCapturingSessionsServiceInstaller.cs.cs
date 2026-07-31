using Medora.BAL.Domains.SignalRCapturingSessions.Concretes.Services;
using Medora.BAL.Domains.SignalRCapturingSessions.Contracts.Services;

namespace Medora.BAL.Domains.SignalRCapturingSessions.ServiceInstaller
{
    public class SignalRCapturingSessionsServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ISignalRCapturingSessionsService, SignalRCapturingSessionsService>();
        }
    }
}
