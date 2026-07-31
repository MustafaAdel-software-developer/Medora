public interface IDiagnosisUnitOfWork : IBaseUnitOfWork<Diagnosis>
{
    Task<List<DiagnosisForReadDto>> GetDiagnosisAsync(SieveModel sieveModel);

    Task<DiagnosisForReadDto> GetDiagnosisByIdAsync(string key);
}