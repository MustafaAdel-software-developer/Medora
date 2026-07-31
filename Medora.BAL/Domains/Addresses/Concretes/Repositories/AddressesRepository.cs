public class AddressesRepository : BaseRepository<Addresses>, IAddressesRepository
{
    public AddressesRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<AddressesForReadDto> GetAddressDetailsByAddressId(Guid id)
    {
        return await _table.Where(a => a.Id == id).Select(a => new AddressesForReadDto
        {
            City = a.City,
            State = a.State,
            LineOne = a.LineOne,
            LineTwo = a.LineTwo,
            ZipCode = a.ZipCode,
        }).FirstOrDefaultAsync();
    }
    public async Task<List<AddressesForReadDto>> GetAddressesDetailsByAddressesIds(List<Guid> ids)
    {
        return await _table.AsNoTracking().Where(a => ids.Contains(a.Id)).Select(a => new AddressesForReadDto
        {
            City = a.City,
            State = a.State,
            LineOne = a.LineOne,
            LineTwo = a.LineTwo,
            ZipCode = a.ZipCode,
        }).ToListAsync();
    }

    public async Task<string> GetStateName(Guid id)
    => await _table.AsNoTracking()
        .Where(a => a.Id == id)
        .Select(a => a.State)
        .FirstOrDefaultAsync();
}