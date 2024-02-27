public interface IJoiningRequestsRepository : IBaseRepository<JoiningRequests>
{
    Task<List<JoiningRequestsQueueReadDto>> GetJoiningRequestsByEntityIdAsync(Guid entityId);

    Task<List<Guid>> GetJoinedRequestEntityIdsForUser(string userId);
}