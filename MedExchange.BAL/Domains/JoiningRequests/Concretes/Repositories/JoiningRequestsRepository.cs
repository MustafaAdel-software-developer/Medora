public class JoiningRequestsRepository : BaseRepository<JoiningRequests>, IJoiningRequestsRepository
{
    public JoiningRequestsRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<Guid>> GetJoinedRequestEntityIdsForUser(string userId)
    {
        var entitiesId = await _table.AsNoTracking()
             .Where(j => j.ApplicationUserId == userId)
             .Select(j => j.EntityId)
             .ToListAsync();
        return entitiesId;
    }

    public async Task<List<JoiningRequestsQueueReadDto>> GetJoiningRequestsByEntityIdAsync(Guid entityId)
    {
        var query = _table.AsNoTracking()
            .Where(x => x.EntityId == entityId && x.Status == Status.Pending)
            .Select(q => new JoiningRequestsQueueReadDto
            {
                Id = q.Id,
                UserName = new NamingFormatter()
                {
                    FirstName = q.ApplicationUser.FirstName,
                    LastName = q.ApplicationUser.LastName,
                    NamingFormatterType = "FL"
                }.ToString(),
                UserEmail = q.ApplicationUser.Email,
                ApplicationUserId = q.ApplicationUserId,
                RequestDate = DateTime.SpecifyKind(q.RequestDate, DateTimeKind.Utc)
            });

        var results = await query
            .AsSplitQuery()
            .ToListAsync();

        return results;
    }
}