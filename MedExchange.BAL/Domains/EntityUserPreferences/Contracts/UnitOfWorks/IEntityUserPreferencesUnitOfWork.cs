namespace MedExchange.BAL.Domains.EntityUserPreferences.Contracts.UnitOfWorks
{
    public interface IEntityUserPreferencesUnitOfWork : IBaseUnitOfWork<Common.Entities.EntityUserPreferences>
    {
        Task<UserPreferencesForReadDto> GetUserPreferences(Guid entityUserId);
        Task<bool> CheckUserPreferenceValue(UserPreferenceForCreateOrUpdateDto dto);
        Task<UserPreferenceForCreateOrUpdateDto> ChangeUserPreferences(UserPreferenceForCreateOrUpdateDto dto);
    }
}
