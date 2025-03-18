namespace MedExchange.BAL.Domains.NPI.Contracts.Services
{
    public interface IEntityUserNotificationsService
    {
        Task CreateUserNotificationsInPractice(Guid entityUserId);
        Task CreateProviderNotificationsInPractice(Guid entityUserId);
        Task CreateOwnerNotifications(Guid entityUserId);
        Task<OneOf<NotificationsForReadDto, Response>> GetEntityUserNotification(Guid? entityUserId);
        Task<Response> UpdateEntityUserNotification(Guid? entityUserId, EntityUserNotificationsForUpdateDto dto);
    }
}