namespace MedExchange.BAL.Domains.EntityUserPreferences.Concretes.UnitOfWorks
{
    public class EntityUserPreferencesUnitOfWork : BaseUnitOfWork<Common.Entities.EntityUserPreferences>, IEntityUserPreferencesUnitOfWork
    {
        private readonly IEntityUserPreferencesRepository _repository;

        public EntityUserPreferencesUnitOfWork(IEntityUserPreferencesRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public async Task<UserPreferencesForReadDto> GetUserPreferences(Guid entityUserId)
            => await _repository.GetUserPreferences(entityUserId);

        public async Task<bool> CheckUserPreferenceValue(UserPreferenceForCreateOrUpdateDto dto)
            => await _repository.CheckUserPreferenceValue(dto);

        public async Task<UserPreferenceForCreateOrUpdateDto> ChangeUserPreferences(UserPreferenceForCreateOrUpdateDto dto)
            => await _repository.ChangeUserPreferences(dto);

    }
}
