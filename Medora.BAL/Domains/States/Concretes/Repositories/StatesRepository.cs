public class StatesRepository : BaseRepository<States>, IStatesRepository
{
    private readonly ISieveProcessor _sieveProcessor;
    public StatesRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor) : base(dbContext)
    {
        _sieveProcessor = sieveProcessor;
    }

    public async Task<List<string>> GetStates()
    {
        var states = await _table.AsNoTracking()
        .OrderBy(s => s.Name)
        .Select(s => s.Name)
        .ToListAsync();
        //var sieveModel = new SieveModel();
        //sieveModel.Sorts = "-Name";
        //querayble = _sieveProcessor.Apply(sieveModel, querayble);
        //var states = await querayble.ToListAsync();
        return states;
    }
}