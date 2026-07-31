public interface ICptCodesRepository : IBaseRepository<CptCodes>
{
    Task<List<CptCodesForReadDto>> GetCptCodes(SieveModel sieveModel, string filterString);
}