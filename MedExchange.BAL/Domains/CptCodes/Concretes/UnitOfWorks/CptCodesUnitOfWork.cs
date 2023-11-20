public class CptCodesUnitOfWork : BaseUnitOfWork<CptCodes>, ICptCodesUnitOfWork
{
    private readonly ICptCodesRepository _repository;

    public CptCodesUnitOfWork(IBaseRepository<CptCodes> repsitory, ICptCodesRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<CptCodesForReadDto>> GetCptCodes(SieveModel sieveModel, string filterString)
    => await _repository.GetCptCodes(sieveModel, filterString);
}