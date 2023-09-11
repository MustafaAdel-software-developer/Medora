namespace MedExchange.DAL.Concretes.Services.AuthService
{
    public class GraphService : IGraphService
    {
        private readonly HttpClient _client;

        public GraphService(HttpClient client)
        {
            _client = client;
        }

        public async Task<HttpResponseMessage> ValidateToken(string token)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "v1.0/me");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return await _client.SendAsync(request);
        }
    }
}
