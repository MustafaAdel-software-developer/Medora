public interface IUserJourneyRepository : IBaseRepository<UserJourney>
{
    Task<UserJourneyForReadDto> GetLastRecordAsync(Guid entityId);
}