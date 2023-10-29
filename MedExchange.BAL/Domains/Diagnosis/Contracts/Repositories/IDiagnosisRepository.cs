public interface IDiagnosisRepository : IBaseRepository<Diagnosis>
{
    Task<List<DiagnosisForReadDto>> GetAllDiagnosis(SieveModel sieveModel);

    Task<DiagnosisForReadDto> GetDiagnosisById(string id);
    Task<int> GetDiagnosisCount(SieveModel sieveModel);
}