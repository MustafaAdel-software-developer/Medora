public class AssignTaxonomiesRepository : BaseRepository<AssignTaxonomies>, IAssignTaxonomiesRepository
{
    public AssignTaxonomiesRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<AssignTaxonomies>> GetAllAssignedTaxonomiesByIdentifierIdAsync(Guid identifierId)
    {
        return await _table.Where(a => a.IdentifierId == identifierId).ToListAsync();
    }
}