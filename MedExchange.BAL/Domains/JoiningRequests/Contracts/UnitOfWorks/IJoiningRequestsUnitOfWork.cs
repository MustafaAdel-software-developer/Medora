public interface IJoiningRequestsUnitOfWork : IBaseUnitOfWork<JoiningRequests>
{
    Task<List<JoiningRequestsQueueReadDto>> GetJoiningRequestsByEntityIdAsync(Guid entityId);
}