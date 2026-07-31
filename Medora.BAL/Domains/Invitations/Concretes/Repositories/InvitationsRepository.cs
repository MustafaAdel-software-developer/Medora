public class InvitationsRepository : BaseRepository<Invitations>, IInvitationRepository
{
    private readonly IUserService _userService;
    public InvitationsRepository(ApplicationDbContext dbContext, IUserService userService) : base(dbContext)
    {
        _userService = userService;
    }

    public async Task<List<Invitations>> GetInvitationRequestsByEntityIdAsync(Guid entityId)
    {
        var query = _table.AsNoTracking()
            .Where(i => i.EntityId == entityId && i.ApplicationUserId == null)
            .Select(i => new Invitations
            {
                Id = i.Id,
                InvitationDate = DateTime.SpecifyKind(i.InvitationDate, DateTimeKind.Utc),
                InvitedUserEmail = i.InvitedUserEmail,
                ResendInvitationDate= i.ResendInvitationDate!=null? DateTime.SpecifyKind(i.ResendInvitationDate.Value, DateTimeKind.Utc):null,
                Status = i .Status,
                StaffRole = i.StaffRole,
                IsProvider = i.IsProvider,
            });

        var results = await query
            .AsSplitQuery()
            .ToListAsync();

        return results;
    }

    public async Task<HashSet<string>> GetInvitedUsersAsAProviderByEntityId(Guid entityId)
    {
        var result = await _table.AsNoTracking()
            .Where (i => i.EntityId == entityId && i.Status == Status.Approved && i.IsProvider && i.ApplicationUserId != null)
            .Select(i => i.ApplicationUserId)
            .ToListAsync();
        return result.Adapt<HashSet<string>>();
    }

    public async Task<List<SystemAdminInvitationsForReadDto>> GetSystemAdminInvitation()
    {
        var result = await 
            _table.AsNoTracking()
            .Where(i => i.EntityId == Guid.Empty && i.ApplicationUserId == null)
            .Select(i => new SystemAdminInvitationsForReadDto
            {
                Id = i.Id,
                Email = i.InvitedUserEmail,
                Status = i.Status,
            })
            .ToListAsync();
        return result;
    }
}