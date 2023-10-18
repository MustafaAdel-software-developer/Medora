public interface IAssignTaxonomiesRepository : IBaseRepository<AssignTaxonomies>
{
    Task<List<AssignTaxonomies>> GetAllAssignedTaxonomiesByIdentifierIdAsync(Guid identifierId);
}