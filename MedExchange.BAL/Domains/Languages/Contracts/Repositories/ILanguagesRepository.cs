namespace MedExchange.BAL.Domains.Languages.Contracts.Repositories
{
    public interface ILanguagesRepository : IBaseRepository<SystemSupportedLanguages>
    {
        Task<List<SystemSupportedLanguagesForReadDto>> GetLanguages();
    }
}
