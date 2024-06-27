public class LocationsRepository : BaseRepository<Locations>, ILocationsRepository
{
    public LocationsRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<Guid> GetAddressIdByLocationId(Guid locationId)
        => await _table.Where(l => l.Id == locationId)
                   .Select(l => l.AddressId)
                   .FirstOrDefaultAsync();

    public async Task<Guid> GetEntityPrincipalLocationByEntityId(Guid entityId)
    => await _table.AsNoTracking()
        .Where(l => l.EntityId == entityId &&
        (l.Name.Contains("Entity Principal Address") || l.Name.Contains("Home Address")))
        .Select(l => l.AddressId)
        .FirstOrDefaultAsync();

    public async Task<string> GetLocationName(Guid locationId)
        => await _table.AsNoTracking().Where(l => l.Id == locationId)
                       .Select(l => l.Name)
                       .FirstOrDefaultAsync();
    public async Task<List<LocationForReadDto>> GetLocationsDetailsByIds(List<Guid> ids)
    {
        return await _table.AsNoTracking().Where(l => ids.Contains(l.Id)).Select(l => new LocationForReadDto
        {
            Name = l.Name,
            Id = l.Id,
            Address = new AddressesForReadDto
            {
                LineOne = l.Address.LineOne,
                LineTwo = l.Address.LineTwo,
                City = l.Address.City,
                State = l.Address.State,
                ZipCode = l.Address.ZipCode
            },
            IsEnabled= l.IsEnabled
        }).ToListAsync();
    }
    public async Task<List<Locations>> GetLocationsByEntityId(Guid entityId , bool isEnabled)
    {
        var query = _table
            .AsNoTracking()
            .Include(l => l.Address)
            .Where(l =>
                l.EntityId == entityId &&
                l.AddressId != l.Entity.EntityPrincipalAddressId
            );

        if (isEnabled)
            query = query.Where(l => l.IsEnabled);

        return await query.ToListAsync();
    }

    public async Task<List<Guid>> GetLocationsIdByEntityId(Guid entityId)
        => await _table.Where(l => l.EntityId == entityId)
                       .Select(l => l.Id).ToListAsync();
}