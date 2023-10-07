public class TaxonomiesRepository : BaseRepository<Taxonomies>, ITaxonomiesRepository
{
    public TaxonomiesRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<TaxonomiesForReadDto>> GetAllTaxonomies()
    {
        var taxonomies = await _table.AsNoTracking().ToListAsync();
        var mappedTaxonomies = taxonomies.Adapt<List<TaxonomiesForReadDto>>();
        return mappedTaxonomies;
    }

    public async Task<TaxonomiesForReadDto> GetTaxonomyById(int id)
    {
        var taxonomy = await _table.AsNoTracking().FirstOrDefaultAsync(p => p.Key == id);
        var mappedTaxonomy = taxonomy.Adapt<TaxonomiesForReadDto>();
        return mappedTaxonomy;
    }
}