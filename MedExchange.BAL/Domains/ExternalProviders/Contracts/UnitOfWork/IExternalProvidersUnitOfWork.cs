namespace MedExchange.BAL.Domains.ExternalProviders.Contracts.UnitOfWork
{
    public interface IExternalProvidersUnitOfWork : IBaseUnitOfWork<Common.Entities.ExternalProviders>
    {
        Task<List<ExternalProvidersReadDto>> GetExternalProviders(Guid entityId);

        Task<OneOf<ExternalProvidersReadDto, Response>> CreateExternalProvider(ExternalProvidersCreateDto providerDto);
    }
}