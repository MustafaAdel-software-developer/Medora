namespace MedExchange.Common.Contracts.Services.AuthService
{
    public interface IGraphService
    {
        Task<HttpResponseMessage> ValidateToken(string token);
    }
}
