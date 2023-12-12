public interface IGlobalInfoRepository : IBaseRepository<GlobalInfo>
{
    Task<GlobalInfo> GetGlobalInfoDetails();
}