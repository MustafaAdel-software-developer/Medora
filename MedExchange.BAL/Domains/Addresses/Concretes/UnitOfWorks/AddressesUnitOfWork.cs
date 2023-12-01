public class AddressesUnitOfWork : BaseUnitOfWork<Addresses>, IAddressesUnitOfWork
{
    private readonly IAddressesRepository _repository;

    public AddressesUnitOfWork(IBaseRepository<Addresses> repsitory, IAddressesRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<AddressesForReadDto> GetAddressDetailsByAddressIdAsync(Guid id)
    {
        return await _repository.GetAddressDetailsByAddressId(id);
    }

    public async Task<List<AddressesForReadDto>> GetAddressesDetailsByAddressesIds(List<Guid> ids)
    => await _repository.GetAddressesDetailsByAddressesIds(ids);

    public async Task<string> GetStateName(Guid id)
    => await _repository.GetStateName(id);
}