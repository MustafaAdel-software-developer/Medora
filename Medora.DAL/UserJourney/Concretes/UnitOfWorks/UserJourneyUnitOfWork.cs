public class UserJourneyUnitOfWork : BaseUnitOfWork<UserJourney>, IUserJourneyUnitOfWork
{
    private readonly IUserJourneyRepository _repository;
    public UserJourneyUnitOfWork(IBaseRepository<UserJourney> repsitory, IUserJourneyRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<UserJourneyForReadDto> GetLastRecord(Guid entityId)
    {
        return await _repository.GetLastRecordAsync(entityId);
    }
}