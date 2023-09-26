namespace MedExchange.BAL.Domains.Languages.Concretes.Repositories
{
    public class LanguagesRepository : BaseRepository<SystemSupportedLanguages>, ILanguagesRepository
    {
        public LanguagesRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<SystemSupportedLanguagesForReadDto>> GetLanguages()
        {
            var languages = await _table.AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(l => new SystemSupportedLanguagesForReadDto
            {
                Id = l.Id,
                Language = l.Name
            })
            .ToListAsync();

            return languages;
        }
    }
}
