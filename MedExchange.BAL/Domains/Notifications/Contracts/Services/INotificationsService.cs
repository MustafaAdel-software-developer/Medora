namespace MedExchange.BAL.Domains.NPI.Contracts.Services
{
    public interface INotificationsService
    {
        Task<Response> HandleNotificationResponseAsync(Notifications notification, NotificationsForUpdateDto notify);
    }
}