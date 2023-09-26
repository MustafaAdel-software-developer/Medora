namespace MedExchange.BAL.Domains.Languages.Concretes.UnitOfWorks
{
    public class LanguagesUnitOfWork : BaseUnitOfWork<SystemSupportedLanguages>, ILanguagesUnitOfWork
    {
        private readonly ILanguagesRepository _repository;

        public LanguagesUnitOfWork(IBaseRepository<SystemSupportedLanguages> repsitory, ILanguagesRepository repository) : base(repsitory)
        {
            _repository = repository;
        }

        public async Task<List<SystemSupportedLanguagesForReadDto>> GetLanguages()
        => await _repository.GetLanguages();
    }
}
