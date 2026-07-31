public class TaxonomiesUnitOfWork : BaseUnitOfWork<Taxonomies>, ITaxonomiesUnitOfWork
{
    private readonly IGenericService _genericService;
    private readonly ITaxonomiesRepository _repository;

    public TaxonomiesUnitOfWork(IBaseRepository<Taxonomies> repsitory, ITaxonomiesRepository repository, IGenericService genericService) : base(repsitory)
    {
        _repository = repository;
        _genericService = genericService;
    }

    public async Task<List<TaxonomiesForReadDto>> GetTaxonomiesAsync()
    {
        var taxonomiesRecords = await _repository.GetAllTaxonomies();
        return await _genericService.GetDtoAsATreeTask(taxonomiesRecords);
    }

    public async Task<TaxonomiesForReadDto> GetTaxonomyByIdAsync(int id)
    {
        return await _repository.GetTaxonomyById(id);
    }
}