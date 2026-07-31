public class NPIsRepository : BaseRepository<NPIs>, INPIsRepository
{
    public NPIsRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<NPIs>> GetNPIsByIdentifierIdAsync(Guid identifierId)
    {
        return await _table.Where(a => a.IdentifierId == identifierId).ToListAsync();
    }

    public async Task<string> GetProviderNpiByUserIdAsync(string userId)
     =>    await _table
        .AsNoTracking()
        .Where(n => n.Identifier.ApplicationUser.Id == userId && n.Identifier.ModelType == EntityType.Individual)
        .Select(n => n.NpiNumber)
        .FirstOrDefaultAsync();

    // Returns a dictionary mapping userId to NPI for the provided user IDs
    public async Task<Dictionary<string, string>> GetProvidersNpiByUserIdsAsync(IEnumerable<string> userIds)
    {
        return await _table
            .AsNoTracking()
            .Where(n =>
                userIds.Contains(n.Identifier.ApplicationUser.Id) &&
                n.Identifier.ModelType == EntityType.Individual)
            .GroupBy(n => n.Identifier.ApplicationUser.Id)
            .Select(g => new
            {
                UserId = g.Key,
                Npi = g.Select(x => x.NpiNumber).FirstOrDefault()
            })
            .ToDictionaryAsync(x => x.UserId, x => x.Npi);
    }

}