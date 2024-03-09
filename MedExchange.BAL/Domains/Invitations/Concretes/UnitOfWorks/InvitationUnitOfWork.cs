public class InvitationUnitOfWork : BaseUnitOfWork<Invitations>, IInvitationUnitOfWork
{
    private readonly IInvitationRepository _repository;

    public InvitationUnitOfWork(IBaseRepository<Invitations> repsitory, IInvitationRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<Invitations>> GetInvitationRequestsByEntityIdAsync(Guid entityId)
    {
        return await _repository.GetInvitationRequestsByEntityIdAsync(entityId);
    }

    public async Task<HashSet<string>> GetInvitedUsersAsAProviderByEntityId(Guid entityId)
        => await _repository.GetInvitedUsersAsAProviderByEntityId(entityId);

    public async Task<List<SystemAdminInvitationsForReadDto>> GetSystemAdminInvitation()
        => await _repository.GetSystemAdminInvitation();
}