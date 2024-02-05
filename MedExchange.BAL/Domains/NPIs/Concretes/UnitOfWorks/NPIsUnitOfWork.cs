public class NPIsUnitOfWork : BaseUnitOfWork<NPIs>, INPIsUnitOfWork
{
    private readonly INPIsRepository _repository;

    public NPIsUnitOfWork(IBaseRepository<NPIs> repsitory, INPIsRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<NPIsForReadDto>> GetAllNPIsByIdentifierId(Guid Id)
    {
        var npis = await _repository.GetNPIsByIdentifierIdAsync(Id);
        var mappedNPIs = npis.Adapt<List<NPIsForReadDto>>();
        return mappedNPIs;
    }
}