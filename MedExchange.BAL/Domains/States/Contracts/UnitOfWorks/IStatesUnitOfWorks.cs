public interface IStatesUnitOfWork : IBaseUnitOfWork<States>
{
    Task<List<string>> GetStates();
}