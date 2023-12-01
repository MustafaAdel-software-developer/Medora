public interface IAddressesRepository : IBaseRepository<Addresses>
{
    Task<AddressesForReadDto> GetAddressDetailsByAddressId(Guid id);

    Task<string> GetStateName(Guid id);
    Task<List<AddressesForReadDto>> GetAddressesDetailsByAddressesIds(List<Guid> ids);
}