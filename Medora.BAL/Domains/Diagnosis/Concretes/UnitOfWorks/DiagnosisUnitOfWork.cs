public class DiagnosisUnitOfWork : BaseUnitOfWork<Diagnosis>, IDiagnosisUnitOfWork
{
    private readonly IDiagnosisRepository _repository;
    private readonly IGenericService _genericService;

    public DiagnosisUnitOfWork(IBaseRepository<Diagnosis> repsitory, IDiagnosisRepository repository, IGenericService genericService) : base(repsitory)
    {
        _repository = repository;
        _genericService = genericService;
    }

    public async Task<List<DiagnosisForReadDto>> GetDiagnosisAsync(SieveModel sieveModel)
    {
        var diagnosisRecords = await _repository.GetAllDiagnosis(sieveModel);
        var count = diagnosisRecords.Count;
        if (diagnosisRecords.Count > 0)
            diagnosisRecords[0].Count = count;
        return await _genericService.GetDtoAsATreeTask(diagnosisRecords);
    }

    public async Task<DiagnosisForReadDto> GetDiagnosisByIdAsync(string key)
    {
        return await _repository.GetDiagnosisById(key);
    }
}