public interface INPIsRepository : IBaseRepository<NPIs>
{
    Task<List<NPIs>> GetNPIsByIdentifierIdAsync(Guid identifierId);

    Task<string> GetProviderNpiByUserIdAsync(string userId);

    Task<Dictionary<string, string>> GetProvidersNpiByUserIdsAsync(IEnumerable<string> userIds);
}