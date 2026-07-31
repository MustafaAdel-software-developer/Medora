public interface IDueDiligenceUnitOfWork : IBaseUnitOfWork<DueDiligenceVerificationQueues>
{
    Task<(List<DueDiligenceInfoForAllReadDto>, int)> GetAllDueDiligenceQueue(SieveModel sieveModel);

    Task<DueDiligenceInfoForOneReadDto> GetDueDiligenceById(Guid id);

    Task<DateTime?> GetDueDiligenceApprovalDateByIdentitificationIdAsync(Guid id);
}