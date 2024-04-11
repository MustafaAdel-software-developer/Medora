namespace MedExchange.BAL.Domains.EntityUserPreferences.Contracts.Repositories
{
    public interface IEntityUserPreferencesRepository : IBaseRepository<Common.Entities.EntityUserPreferences>
    {
        Task<UserPreferencesForReadDto> GetUserPreferences(Guid entityUserId);
        Task<bool> CheckUserPreferenceValue(UserPreferenceForCreateOrUpdateDto dto);
        Task<UserPreferenceForCreateOrUpdateDto> ChangeUserPreferences(UserPreferenceForCreateOrUpdateDto dto);
    }
}
