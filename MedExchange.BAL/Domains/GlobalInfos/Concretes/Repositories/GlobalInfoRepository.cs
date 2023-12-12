public class GlobalInfoRepository : BaseRepository<GlobalInfo>, IGlobalInfoRepository
{
    public GlobalInfoRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<GlobalInfo> GetGlobalInfoDetails()
    {
        return await _table.AsNoTracking().Include(gi => gi.MedExchangeCorporateAddress).FirstOrDefaultAsync();
    }
}