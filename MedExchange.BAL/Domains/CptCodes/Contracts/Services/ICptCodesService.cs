namespace MedExchange.BAL.Domains.CptCode.Contracts.Services;
public interface ICptCodesService
{
    Task<List<CptCodesForReadDto>> GetCptCodes(SieveModel sieveModel);
}
