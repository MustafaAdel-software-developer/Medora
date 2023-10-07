public interface ITaxonomiesUnitOfWork : IBaseUnitOfWork<Taxonomies>
{
    Task<List<TaxonomiesForReadDto>> GetTaxonomiesAsync();

    Task<TaxonomiesForReadDto> GetTaxonomyByIdAsync(int id);
}