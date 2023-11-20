public class CptCodesRepository : BaseRepository<CptCodes>, ICptCodesRepository
{
    private readonly ISieveProcessor _sieveProcessor;

    public CptCodesRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor) : base(dbContext)
    {
        _sieveProcessor = sieveProcessor;
    }

    public async Task<List<CptCodesForReadDto>> GetCptCodes(SieveModel sieveModel, string filterString)
    {
        IQueryable<CptCodesForReadDto> cptCodesQuery = _table.AsNoTracking()
            .Select(c => new CptCodesForReadDto
            {
                Id = c.Id,
                CPTCode = c.CPTCode,
                CriticalMod = c.CriticalMod,
                Description = c.Description,
                FriendlyFull = c.FriendlyFull,
                FriendlyShort = c.FriendlyShort
            });

        if (sieveModel.Filters != null && sieveModel.Filters.Any(char.IsDigit))
        {
            string digitsFilter = new string(sieveModel.Filters.Where(char.IsDigit).ToArray());
            cptCodesQuery = cptCodesQuery.OrderBy(c => !c.CPTCode.StartsWith(digitsFilter))
                .ThenBy(c => c.CPTCode);
        }
        else if (filterString != null && !sieveModel.Filters.Any(char.IsDigit))
        {
            var searchTerms = filterString.Split(' ');
            if (sieveModel.Filters.Contains("FriendlyShort"))
                cptCodesQuery = cptCodesQuery.OrderBy(c => !c.FriendlyShort.StartsWith(searchTerms[0])).ThenBy(c => c.CPTCode);
            if (sieveModel.Filters.Contains("Description"))
                cptCodesQuery = cptCodesQuery.OrderBy(c => !c.Description.StartsWith(searchTerms[0])).ThenBy(c => c.CPTCode);
        }
        else
            cptCodesQuery = cptCodesQuery.OrderBy(c => c.CPTCode);

        var sortedCptCodes = _sieveProcessor.Apply(sieveModel, cptCodesQuery);

        return await sortedCptCodes.ToListAsync();
    }
}