public class JoiningRequestsUnitOfWork : BaseUnitOfWork<JoiningRequests>, IJoiningRequestsUnitOfWork
{
    private readonly IJoiningRequestsRepository _repository;

    public JoiningRequestsUnitOfWork(IBaseRepository<JoiningRequests> repsitory, IJoiningRequestsRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<JoiningRequestsQueueReadDto>> GetJoiningRequestsByEntityIdAsync(Guid entityId)
    {
        return await _repository.GetJoiningRequestsByEntityIdAsync(entityId);
    }
}