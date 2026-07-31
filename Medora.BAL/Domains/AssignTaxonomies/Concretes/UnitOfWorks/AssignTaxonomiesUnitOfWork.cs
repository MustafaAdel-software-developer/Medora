public class AssignTaxonomiesUnitOfWork : BaseUnitOfWork<AssignTaxonomies>, IAssignTaxonomiesUnitOfWork
{
    private readonly IAssignTaxonomiesRepository _repository;

    public AssignTaxonomiesUnitOfWork(IBaseRepository<AssignTaxonomies> repsitory, IAssignTaxonomiesRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<AssignTaxonomiesForReadDto>> GetAllAssignedTaxonomiesByIdentifierId(Guid Id)
    {
        var assignedTaxonomies = await _repository.GetAllAssignedTaxonomiesByIdentifierIdAsync(Id);
        var mappedAssignedTaxonomies = assignedTaxonomies.Adapt<List<AssignTaxonomiesForReadDto>>();
        return mappedAssignedTaxonomies;
    }
}