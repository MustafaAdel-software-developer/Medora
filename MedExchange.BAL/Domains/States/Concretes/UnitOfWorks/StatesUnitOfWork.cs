public class StatesUnitOfWork : BaseUnitOfWork<States>, IStatesUnitOfWork
{
    private readonly IStatesRepository _repository;

    public StatesUnitOfWork(IBaseRepository<States> repsitory, IStatesRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<string>> GetStates()
    => await _repository.GetStates();
}