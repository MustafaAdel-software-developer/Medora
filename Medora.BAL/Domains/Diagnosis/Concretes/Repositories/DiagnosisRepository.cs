public class DiagnosisRepository : BaseRepository<Diagnosis>, IDiagnosisRepository
{
    private readonly ISieveProcessor _sieveProcessor;

    public DiagnosisRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor) : base(dbContext)
    {
        _sieveProcessor = sieveProcessor;
    }

    private IQueryable<T> ApplyFilters<T>(SieveModel sieveModel, IQueryable<T> query) where T : class
    {
        if (!string.IsNullOrEmpty(sieveModel.Filters) && sieveModel.Filters.Any(char.IsDigit))
        {
            string filter = sieveModel.Filters.Replace(".", "");

            if (!string.IsNullOrEmpty(filter))
                query = query.Where(d => EF.Property<string>(d, "Name").Replace(".", "").Contains(filter));
        }
        else if (!string.IsNullOrEmpty(sieveModel.Filters))
        {
            var searchTerms = sieveModel.Filters.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var filterBuilder = new StringBuilder();

            foreach (var term in searchTerms)
            {
                filterBuilder.Append($"Description@=*{term},");
            }
            string filterQuery = filterBuilder.ToString().TrimEnd(',');
            sieveModel.Filters = filterQuery;
            query = _sieveProcessor.Apply(sieveModel, query);
        }

        return query;
    }

    public async Task<List<DiagnosisForReadDto>> GetAllDiagnosis(SieveModel sieveModel)
    {
        IQueryable<DiagnosisForReadDto> diagnosisQuery = _table
            .AsNoTracking()
            .Select(d => new DiagnosisForReadDto
            {
                Key = d.Key,
                ParentId = d.ParentId,
                Name = d.Name,
                Description = d.Description,
            });

        diagnosisQuery = ApplyFilters(sieveModel, diagnosisQuery);

        return await diagnosisQuery.ToListAsync();
    }

    public async Task<int> GetDiagnosisCount(SieveModel sieveModel)
    {
        IQueryable<Diagnosis> diagnosis = _table.AsNoTracking();

        diagnosis = ApplyFilters(sieveModel, diagnosis);

        return await diagnosis.CountAsync();
    }

    public async Task<DiagnosisForReadDto> GetDiagnosisById(string key)
    {
        var diagnose = await _table
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Key == key);
        var mappedDiagnose = diagnose.Adapt<DiagnosisForReadDto>();
        return mappedDiagnose;
    }
}