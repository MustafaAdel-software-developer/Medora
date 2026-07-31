public class UserJourneyRepository : BaseRepository<UserJourney>, IUserJourneyRepository
{
    private readonly IGenericService _genericService;
    public UserJourneyRepository(ApplicationDbContext dbContext, IGenericService genericService) : base(dbContext)
    {
        _genericService = genericService;
    }

    public async Task<UserJourneyForReadDto> GetLastRecordAsync(Guid entityId)
    {
        var lastRecord = await _table
        .Where(e => e.EntityId == entityId)
        .OrderByDescending(e => e.CreatedAt)
        .Select(e => new UserJourneyForReadDto
        {
            UserId = e.UserId,
            EntityId = e.EntityId,
            ActionStatus = e.ActionStatus
        })
        .FirstOrDefaultAsync();

        if (lastRecord is not  null)
        return lastRecord;
        return null;
    }
}