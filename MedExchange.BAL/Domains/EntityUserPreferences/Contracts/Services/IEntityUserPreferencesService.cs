namespace MedExchange.BAL.Domains.EntityUserPreferences.Contracts.Services
{
    public interface IEntityUserPreferencesService
    {
        Task MarkPracticeChecklistAsClosed();
        Task MarkBannerAsRead();
        Task<Response> SetDefaultPractice(Guid entityId,bool isDefaultPractice);

    }
}
