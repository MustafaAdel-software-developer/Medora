namespace MedExchange.BAL.Domains.ExternalProviders.Concretes.Repositories
{
    public class ExternalProvidersRepository : BaseRepository<Common.Entities.ExternalProviders>, IExternalProvidersRepository
    {
        private readonly ISieveProcessor _sieveProcessor;

        public ExternalProvidersRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor) : base(dbContext)
        {
            _sieveProcessor = sieveProcessor;
        }

        public async Task<List<ExternalProvidersReadDto>> GetExternalProviders(Guid entityId)
        {
            var externalProviders = _table.AsNoTracking()
                .Where(ep => ep.EntityId == entityId && ep.IsEnabled)
                .AsSplitQuery()
                .Select(ep => new ExternalProvidersReadDto
                {
                    Id = ep.Id.ToString().ToLower(),
                    NPI = ep.NPI,
                    FirstName = ep.FirstName,
                    MiddleName = ep.MiddleName,
                    LastName = ep.LastName,
                    FullName = new NamingFormatter() { FirstName = ep.FirstName, LastName = ep.LastName, MiddleName = ep.MiddleName, NamingFormatterType = "FmL" }.ToString()
                });

            var providers = await externalProviders.ToListAsync();
            return providers.OrderBy(ep => ep.FullName).ToList();
        }
    }
}