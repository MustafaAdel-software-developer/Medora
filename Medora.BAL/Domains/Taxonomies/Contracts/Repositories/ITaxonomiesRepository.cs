public interface ITaxonomiesRepository : IBaseRepository<Taxonomies>
{
    Task<List<TaxonomiesForReadDto>> GetAllTaxonomies();

    Task<TaxonomiesForReadDto> GetTaxonomyById(int id);
}