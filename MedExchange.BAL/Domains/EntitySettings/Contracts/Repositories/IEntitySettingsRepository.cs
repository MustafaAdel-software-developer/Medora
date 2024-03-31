namespace MedExchange.BAL.Domains.EntitySettings.Contracts.Repositories
{
    public interface IEntitySettingsRepository : IBaseRepository<Common.Entities.EntitySettings>
    {
        Task<GlobalPracticeLimitForReadDto> GetGlobalPracticeLimit(Guid entityId);

        Task<T> ChangeEntitySettings<T>(T dto, Guid entityId) where T : EntitySettingsForCreateOrUpdateDto;

        Task<GeneralSettingsForReadDto> GetGeneralSettings(Guid entityId);
    }
}