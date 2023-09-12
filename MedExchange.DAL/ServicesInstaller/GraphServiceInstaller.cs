namespace MedExchange.DAL.ServicesInstaller
{
    public class GraphServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient<IGraphService, GraphService>(client =>
            {
                client.BaseAddress = new Uri("https://graph.microsoft.com/");
            });
        }
    }
}
