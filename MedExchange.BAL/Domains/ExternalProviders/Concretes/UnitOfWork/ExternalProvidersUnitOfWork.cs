namespace MedExchange.BAL.Domains.ExternalProviders.Concretes.UnitOfWork
{
    public class ExternalProvidersUnitOfWork : BaseUnitOfWork<Common.Entities.ExternalProviders>, IExternalProvidersUnitOfWork
    {
        private readonly IExternalProvidersRepository _repository;
        private readonly ICurrentUser _currentUser;
        private readonly IGenericService _genericService;

        public ExternalProvidersUnitOfWork(IBaseRepository<Common.Entities.ExternalProviders> repsitory, IExternalProvidersRepository repository, ICurrentUser currentUser, IGenericService genericService) : base(repsitory)
        {
            _repository = repository;
            _currentUser = currentUser;
            _genericService = genericService;
        }

        public async Task<List<ExternalProvidersReadDto>> GetExternalProviders(Guid entityId)
        => await _repository.GetExternalProviders(entityId);

        public async Task<OneOf<ExternalProvidersReadDto, Response>> CreateExternalProvider(ExternalProvidersCreateDto providerDto)
        {
            var orderedEntityId = Guid.Parse(_currentUser.GetEntityId());
            var duplicateNPIResult = await IsRecordExistByExpressionAsync(ep => ep.NPI == providerDto.NPI && ep.EntityId == orderedEntityId);
            if (duplicateNPIResult)
                return await _genericService.CreateResponse(ResponseMessages.Error, string.Format(ResponseMessages.ThisNpiRecordIsAlreadyExisted, providerDto.NPI));

            var provider = providerDto.Adapt<Common.Entities.ExternalProviders>();
            provider.EntityId = orderedEntityId;
            provider.IsEnabled = true;
            var createdProvider = await CreateAsync(provider);
            var providerReadDto = new ExternalProvidersReadDto()
            {
                Id = createdProvider.Id.ToString(),
                NPI = createdProvider.NPI,
                FirstName = createdProvider.FirstName,
                MiddleName = createdProvider.MiddleName,
                LastName = createdProvider.LastName,
                FullName = new NamingFormatter() { FirstName = createdProvider.FirstName, MiddleName = createdProvider.MiddleName, LastName = createdProvider.LastName, NamingFormatterType = "FmL" }.ToString()
            };
            return providerReadDto;
        }
    }
}