namespace MedExchange.BAL.Domains.ExternalProviders.Contracts.Repositories
{
    public interface IExternalProvidersRepository : IBaseRepository<Common.Entities.ExternalProviders>
    {
        Task<List<ExternalProvidersReadDto>> GetExternalProviders(Guid entityId);
    }
}