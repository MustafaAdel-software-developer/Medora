namespace MedExchange.BAL.Domains.NPI.Contracts.Services
{
    public interface IUserNotificationsService
    {
        Task CreateProviderNotifications(string userId);
        Task<OneOf<NotificationsForReadDto, Response>> GetUserNotification(bool isAdmin);
        Task<Response> UpdateUserNotification(UserNotificationsForUpdateDto dto);
    }
}