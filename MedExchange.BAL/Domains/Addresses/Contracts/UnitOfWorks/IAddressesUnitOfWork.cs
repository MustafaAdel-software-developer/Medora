public interface IAddressesUnitOfWork : IBaseUnitOfWork<Addresses>
{
    Task<AddressesForReadDto> GetAddressDetailsByAddressIdAsync(Guid id);

    Task<string> GetStateName(Guid id);
    Task<List<AddressesForReadDto>> GetAddressesDetailsByAddressesIds(List<Guid> ids);
}