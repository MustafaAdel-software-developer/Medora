namespace MedExchange.BAL.Domains.JoiningRequest.Contracts.Services
{
    public interface IJoiningRequestsService
    {
        Task<OneOf<JoiningRequestsForReadDto, Response>> AddJoiningRequests(JoiningRequestsForCreateDto dto);

        Task<OneOf<List<JoiningRequestsQueueReadDto>, Response>> GetJoiningRequestsByEntityIdAsync(Guid entityId);

        Task<OneOf<JoiningRequestsForReadDto, Response>> UpdateJoiningRequest(Guid id, JoiningRequestsForUpdateDto dto);
    }
}