namespace MedExchange.BAL.Domains.ServiceCapabilities.Concretes.Repositories
{
    public class ServiceCapabilitiesRepository : BaseRepository<Common.Entities.ServiceCapabilities>, IServiceCapabilitiesRepository
    {
        private readonly ICategoriesUnitOfWork _categoriesUnitOfWork;

        public ServiceCapabilitiesRepository(ApplicationDbContext dbContext, ICategoriesUnitOfWork categoriesUnitOfWork) : base(dbContext)
        {
            _categoriesUnitOfWork = categoriesUnitOfWork;
        }

        public async Task<ServiceCapabilitiesForReadDto> GetServiceCapabilityByIdAsync(Guid id)
        {
            return await _table.AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new ServiceCapabilitiesForReadDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    TagTitle = c.TagTitle,
                    Description = c.Description,
                    IsApplyForAllLocations = c.IsApplyForAllLocations,
                    EntityId = c.EntityId,
                    IsEnabled = c.IsEnabled,
                    Categories = c.ServiceCapabilityCategories!
                        .Where(cc => !cc.IsDeleted && !cc.Category.IsDeleted)
                        .Select(cc => cc.Category.Key)
                        .ToList(),
                    Locations = c.ServiceCapabilityLocations!
                        .Where(cl => !cl.IsDeleted && !cl.Location.IsDeleted)
                        .Select(cl => cl.LocationId)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Common.Entities.ServiceCapabilities?> GetByIdWithIncludesAsync(Guid id)
        {
            return await _table
                .AsSingleQuery()
                .Include(c => c.ServiceCapabilityCategories)
                    .ThenInclude(cc => cc.Category)
                .Include(c => c.ServiceCapabilityLocations)
                    .ThenInclude(cl => cl.Location)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<ServiceCapabilitiesForReadDto>> GetAllServiceCapabilitiesAsync(Guid entityId)
        {
            return await _table.AsNoTracking()
                .Where(c => c.EntityId == entityId)
                .Select(c => new ServiceCapabilitiesForReadDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    TagTitle = c.TagTitle,
                    Description = c.Description,
                    IsApplyForAllLocations = c.IsApplyForAllLocations,
                    EntityId = c.EntityId,
                    IsEnabled = c.IsEnabled,
                    Categories = c.ServiceCapabilityCategories!.Where(cc => cc.Category != null).Select(cc => cc.Category!.Key).ToList(),
                    Locations = c.ServiceCapabilityLocations!.Select(cl => cl.LocationId).ToList()
                })
                .ToListAsync();
        }

        public async Task<Common.Entities.ServiceCapabilities?> GetAssociatedLocationsAsync(Guid capabilityId)
        {
            return await _table
                .AsNoTracking()
                .AsSingleQuery()
                .Include(sc => sc.ServiceCapabilityLocations)
                    .ThenInclude(scl => scl.Location)
                        .ThenInclude(a => a.Address)
                .FirstOrDefaultAsync(sc => sc.Id == capabilityId);
        }

        public async Task<List<ServiceCapabilitiesForReadDto>> GetServiceCapabilitiesForService(Guid entityId, HashSet<string> serviceCategoryKeys, List<Guid> serviceLocationIds)
        {
            if (!serviceCategoryKeys.Any() || !serviceLocationIds.Any())
                return new List<ServiceCapabilitiesForReadDto>();

            // Get capabilities for this entity
            var capabilities = await _table.AsNoTracking()
                .AsSingleQuery()
                .Include(c => c.ServiceCapabilityCategories)
                    .ThenInclude(scc => scc.Category)
                .Include(c => c.ServiceCapabilityLocations)
                .Where(c =>
                    c.EntityId == entityId &&
                    c.IsEnabled &&
                    (c.IsApplyForAllLocations ||
                     c.ServiceCapabilityLocations.Any(scl => serviceLocationIds.Contains(scl.LocationId)))
                )
                .ToListAsync();

            var result = new List<ServiceCapabilitiesForReadDto>();

            var serviceCategoriesWithAncestors = await _categoriesUnitOfWork
                .GetAllAncestorsIncludingSelfAsync(serviceCategoryKeys);

            var serviceCategoriesSet = new HashSet<string>(
                serviceCategoriesWithAncestors, StringComparer.OrdinalIgnoreCase);

            foreach (var capability in capabilities)
            {
                // Check category match using hierarchy service
                var capabilityCategories = capability.ServiceCapabilityCategories
                    .Select(scc => scc.Category?.Key)
                    .Where(k => !string.IsNullOrEmpty(k));

                bool isCategoryMatch = capabilityCategories.Any(cc => serviceCategoriesSet.Contains(cc));
                if (!isCategoryMatch)
                    continue;

                // Add matching capability
                result.Add(new ServiceCapabilitiesForReadDto
                {
                    Id = capability.Id,
                    Title = capability.Title,
                    TagTitle = capability.TagTitle,
                    Description = capability.Description,
                    IsApplyForAllLocations = capability.IsApplyForAllLocations,
                    EntityId = capability.EntityId,
                    IsEnabled = capability.IsEnabled,
                    Categories = capability.ServiceCapabilityCategories
                        .Where(scc => scc.Category != null && !scc.Category.IsDeleted)
                        .Select(scc => scc.Category!.Key)
                        .Distinct()
                        .ToList(),
                    Locations = capability.ServiceCapabilityLocations
                        .Where(scl => scl.Location != null && !scl.Location.IsDeleted)
                        .Select(scl => scl.LocationId)
                        .Distinct()
                        .ToList()
                });
            }

            return result;
        }

        public async Task<List<ServiceCapabilitiesForReadDto>> GetLocationCapabilities(Guid entityId, Guid locationId)
        {
            // Optimized query to filter capabilities by location at the database level
            var query = _table
            .AsNoTracking()
            .AsSingleQuery()
            .Include(c => c.ServiceCapabilityCategories)
                .ThenInclude(scc => scc.Category)
            .Include(c => c.ServiceCapabilityLocations)
            .Where(c =>
                c.EntityId == entityId &&
                c.IsEnabled &&
                (
                    c.IsApplyForAllLocations ||
                    c.ServiceCapabilityLocations.Any(scl => scl.LocationId == locationId)
                )
            );

            return await query
                .Select(c => new ServiceCapabilitiesForReadDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    TagTitle = c.TagTitle,
                    Description = c.Description,
                    IsApplyForAllLocations = c.IsApplyForAllLocations,
                    EntityId = c.EntityId,
                    IsEnabled = c.IsEnabled,
                    Categories = c.ServiceCapabilityCategories
                        .Where(scc => scc.Category != null && !scc.Category.IsDeleted)
                        .Select(scc => scc.Category!.Key)
                        .Distinct()
                        .ToList(),
                    Locations = c.ServiceCapabilityLocations
                        .Where(scl => scl.Location != null && !scl.Location.IsDeleted)
                        .Select(scl => scl.LocationId)
                        .Distinct()
                        .ToList()
                })
                .ToListAsync();
        }
    }
}
