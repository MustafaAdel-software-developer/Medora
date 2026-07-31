namespace Medora.DAL.UserJourne.Contracts.Services
{
    public interface IUserJourneyService
    {
        Task<OneOf<UserJourneyForReadDto, Response>> GetLastRecord(Guid entityId);

    }
}
