public interface ICptCodesUnitOfWork : IBaseUnitOfWork<CptCodes>
{
    Task<List<CptCodesForReadDto>> GetCptCodes(SieveModel sieveModel, string filterString);
}