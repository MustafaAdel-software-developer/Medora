public class DueDiligenceUnitOfWork : BaseUnitOfWork<DueDiligenceVerificationQueues>, IDueDiligenceUnitOfWork
{
    private readonly IDueDiligenceRepository _repository;

    public DueDiligenceUnitOfWork(IBaseRepository<DueDiligenceVerificationQueues> repsitory, IDueDiligenceRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<(List<DueDiligenceInfoForAllReadDto>, int)> GetAllDueDiligenceQueue(SieveModel sieveModel)
    {
        return await _repository.GetAllDueDiligenceQueue(sieveModel);
    }

    public async Task<DueDiligenceInfoForOneReadDto> GetDueDiligenceById(Guid id)
    {
        return await _repository.GetDueDiligenceById(id);
    }

    public async Task<DateTime?> GetDueDiligenceApprovalDateByIdentitificationIdAsync(Guid id)
    {
        return await _repository.GetDueDiligenceApprovalDateByIdentitificationId(id);
    }
}