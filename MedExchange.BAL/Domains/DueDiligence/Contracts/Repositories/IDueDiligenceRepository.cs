public interface IDueDiligenceRepository : IBaseRepository<DueDiligenceVerificationQueues>
{
    Task<(List<DueDiligenceInfoForAllReadDto>, int)> GetAllDueDiligenceQueue(SieveModel sieveModel);

    Task<DueDiligenceInfoForOneReadDto> GetDueDiligenceById(Guid id);

    Task<DateTime?> GetDueDiligenceApprovalDateByIdentitificationId(Guid id);
}