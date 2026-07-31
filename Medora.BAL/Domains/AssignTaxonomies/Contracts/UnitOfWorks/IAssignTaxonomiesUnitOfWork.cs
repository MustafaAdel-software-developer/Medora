public interface IAssignTaxonomiesUnitOfWork : IBaseUnitOfWork<AssignTaxonomies>
{
    Task<List<AssignTaxonomiesForReadDto>> GetAllAssignedTaxonomiesByIdentifierId(Guid Id);
}