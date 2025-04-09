namespace MedExchange.BAL.Domains.SmsLinks.Contracts.Services
{
    public interface ISmsLinksService
    {
        Task<string> ShortenSmsUrl(string messageBody);

        Task<OneOf<string, Response>> GetBaseUrlFromShortId(string shortId);
    }
}