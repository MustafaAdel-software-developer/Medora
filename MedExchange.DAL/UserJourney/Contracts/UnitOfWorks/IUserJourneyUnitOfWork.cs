public interface IUserJourneyUnitOfWork : IBaseUnitOfWork<UserJourney>
{
    Task<UserJourneyForReadDto> GetLastRecord(Guid entityId);
}
