namespace MedExchange.BAL.Domains.EntityUser.Contracts.Services
{
    public interface IEntityUserService
    {
        Task<OneOf<EntityUserWithCertificationDto, Response>> GetUserEntitiesById(string userId);

        Task<OneOf<List<EntityUsersForReadDto>, Response>> GetEntityUsers(Guid entityId, SieveModel sieveModel);

        Task<Response> UpdateStaff(Guid id, EntityUserForUpdateDto entityUserDto);

        Task<bool> IsProvider(string userId);

        Task<Response> UpdateEntityUserRole(EntityUserRoleForUpdateDto dto);

        Task<Response> RemoveStaff(Guid id);

        Task<List<string>> GetEntityUsersConnectionIds(Guid entityId);

        Task<OneOf<List<InvitationsAsAProviderDto>, Response>> GetInvitedUsersAsAProviderByEntityId(Guid entityId);

        Task SendEmailToPracticeStaff(Guid practiceId, string emailSubject, string emailContent, string nameOf, Guid orderId, NotificationReason notificationReason, NotificationToRenderingOrOrderingEntityUsers? toRenderingOrOrdering = NotificationToRenderingOrOrderingEntityUsers.ToAll);

        Task SendSMSNotificationToPracticeStaff(Guid practiceId, Guid orderId, NotificationReason notificationReason, string SMSContent, NotificationToRenderingOrOrderingEntityUsers? toRenderingOrOrdering = NotificationToRenderingOrOrderingEntityUsers.ToAll);
    }
}