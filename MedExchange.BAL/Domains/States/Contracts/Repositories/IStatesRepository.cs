public interface IStatesRepository : IBaseRepository<States>
{
    Task<List<string>> GetStates();
}