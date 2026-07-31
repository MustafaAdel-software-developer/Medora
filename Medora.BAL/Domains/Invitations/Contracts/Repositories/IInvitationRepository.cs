public interface IInvitationRepository : IBaseRepository<Invitations>
{
    Task<List<Invitations>> GetInvitationRequestsByEntityIdAsync(Guid entityId);
    Task<HashSet<string>> GetInvitedUsersAsAProviderByEntityId(Guid entityId);
    Task<List<SystemAdminInvitationsForReadDto>> GetSystemAdminInvitation();
}