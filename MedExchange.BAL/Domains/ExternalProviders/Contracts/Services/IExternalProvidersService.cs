namespace MedExchange.BAL.Domains.ExternalProviders.Contracts.Services
{
    public interface IExternalProvidersService
    {
        Task<List<ExternalProvidersReadDto>> GetProvidersForInternalEmrOrders(Guid entityId);

        Task<OneOf<ExternalProvidersReadDto, Response>> CreateExternalProvider(ExternalProvidersCreateDto providerDto);
    }
}