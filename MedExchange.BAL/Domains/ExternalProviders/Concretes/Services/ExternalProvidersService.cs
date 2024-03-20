namespace MedExchange.BAL.Domains.ExternalProviders.Concretes.Services
{
    public class ExternalProvidersService : IExternalProvidersService
    {
        private readonly IExternalProvidersUnitOfWork _externalProvidersUnitOfWork;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWorks;
        private readonly IGenericService _genericService;
        private readonly ICurrentUser _currentUser;
        private readonly INPIsUnitOfWork _npIsUnitOfWork;

        public ExternalProvidersService(IExternalProvidersUnitOfWork externalProvidersUnitOfWork, IServicesUnitOfWork servicesUnitOfWork, IEntityUserUnitOfWorks entityUserUnitOfWorks, IGenericService genericService, ICurrentUser currentUser, INPIsUnitOfWork npIsUnitOfWork)
        {
            _externalProvidersUnitOfWork = externalProvidersUnitOfWork;
            _entityUserUnitOfWorks = entityUserUnitOfWorks;
            _genericService = genericService;
            _currentUser = currentUser;
            _npIsUnitOfWork = npIsUnitOfWork;
        }

        public async Task<List<ExternalProvidersReadDto>> GetProvidersForInternalEmrOrders(Guid entityId)
        {
            var externalProvider = await _externalProvidersUnitOfWork.GetExternalProviders(entityId);
            var internalProviders = await _entityUserUnitOfWorks.GetEntityUsersProviders(entityId);
            return internalProviders
                .Select(x => new ExternalProvidersReadDto { Id = x.Id, NPI = x.Npi, FirstName = x.FirstName, MiddleName = x.MiddleName, LastName = x.LastName, FullName = x.FullName, Source = "Internal" })
                .Union(
                    externalProvider
                        .Where(x => internalProviders.All(y => y.Npi != x.NPI))
                        .Select(x => new ExternalProvidersReadDto { Id = x.Id, NPI = x.NPI, FirstName = x.FirstName, MiddleName = x.MiddleName, LastName = x.LastName, FullName = x.FullName, Source = "External" })
                )
                .ToList();
        }

        public async Task<OneOf<ExternalProvidersReadDto, Response>> CreateExternalProvider(ExternalProvidersCreateDto providerDto)
        {
            var provider = await _npIsUnitOfWork.GetSelectedColumnsByCondition(
                n => n.NpiNumber == providerDto.NPI &&
                n.Identifier.ApplicationUser.IsEnabled,
                n => new
                {
                    n.Identifier.EntityId,
                    n.Identifier.ApplicationUser.Id
                });

            if (provider == null)
            {
                return await _externalProvidersUnitOfWork.CreateExternalProvider(providerDto);
            }

            var entityUser = await _entityUserUnitOfWorks.GetSelectedColumnsByCondition(eu =>
                eu.EntityId == provider.EntityId && eu.ApplicationUserId == provider.Id &&
                eu.IsEnabled && eu.IsCertified, eu => eu.Id);

            if (entityUser == Guid.Empty)
            {
                return await _externalProvidersUnitOfWork.CreateExternalProvider(providerDto);
            }
            
            return await _genericService.CreateResponse(ResponseMessages.Error, string.Format(ResponseMessages.ThisNpiRecordIsAlreadyExisted, providerDto.NPI));
        }
    }
}