namespace MedExchange.BAL.Domains.EntitySettings.Concretes.UnitOfWorks
{
    public class EntitySettingsUnitOfWork : BaseUnitOfWork<Common.Entities.EntitySettings>, IEntitySettingsUnitOfWork
    {
        private readonly IEntitySettingsRepository _repository;

        public EntitySettingsUnitOfWork(IBaseRepository<Common.Entities.EntitySettings> repsitory, IEntitySettingsRepository repository) : base(repsitory)
        {
            _repository = repository;
            {
            }
        }

        public async Task<GlobalPracticeLimitForReadDto> GetGlobalPracticeLimit(Guid entityId)
            => await _repository.GetGlobalPracticeLimit(entityId);

        public async Task<T> ChangeEntitySettings<T>(T dto, Guid entityId) where T : EntitySettingsForCreateOrUpdateDto
        => await _repository.ChangeEntitySettings(dto, entityId);

        public async Task<GeneralSettingsForReadDto> GetGeneralSettings(Guid entityId)
        => await _repository.GetGeneralSettings(entityId);

    }
}