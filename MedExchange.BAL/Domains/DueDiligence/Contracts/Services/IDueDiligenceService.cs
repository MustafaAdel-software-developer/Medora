namespace MedExchange.BAL.Domains.DueDiligence.Contracts.Services
{
    public interface IDueDiligenceService
    {
        Task<OneOf<DueDiligenceForReadDto, Response>> UpdateDueDiligence(Guid id, DueDiligenceForUpdateDto dueDiligenceDto);
        Task EntityUsersProvider(Guid id);
        Task<VerificationQueuesForReadDto> GetVerificationQueues(SieveModel sieveModel);
        Task<OneOf<DueDiligenceInfoForOneReadDto, Response>> GetVerificationQueuesById(Guid id);
    }
}