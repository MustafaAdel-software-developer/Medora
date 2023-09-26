namespace MedExchange.BAL.Domains.Languages.Contracts.UnitOfWorks
{
    public interface ILanguagesUnitOfWork : IBaseUnitOfWork<SystemSupportedLanguages>
    {
        Task<List<SystemSupportedLanguagesForReadDto>> GetLanguages();
    }
}
