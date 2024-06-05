namespace MedExchange.BAL.Domains.ServiceCapabilities.Concretes.Services
{
    public class ServiceCapabilitiesService : IServiceCapabilitiesService
    {
        #region Fields
        
        private readonly IServiceCapabilitiesUnitOfWork _serviceCapabilitiesUnitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IGenericService _genericService;
        private readonly ICategoriesUnitOfWork _categoriesUnitOfWork;
        private readonly ILocationsUnitOfWork _locationsUnitOfWork;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly IServicesUnitOfWork _servicesUnitOfWork;
        private readonly IServiceCapabilityLocationsUnitOfWork _serviceCapabilityLocationsUnitOfWork;
        private readonly ILogger<ServiceCapabilitiesService> _logger;

        #endregion

        #region Constructor

        public ServiceCapabilitiesService(
            IServiceCapabilitiesUnitOfWork serviceCapabilitiesUnitOfWork,
            ICurrentUser currentUser,
            IGenericService genericService,
            ICategoriesUnitOfWork categoriesUnitOfWork,
            ILocationsUnitOfWork locationsUnitOfWork,
            IEntityUnitOfWork entityUnitOfWork,
            IServicesUnitOfWork servicesUnitOfWork,
            IServiceCapabilityLocationsUnitOfWork serviceCapabilityLocationsUnitOfWork,
            ILogger<ServiceCapabilitiesService> logger)
        {
            _serviceCapabilitiesUnitOfWork = serviceCapabilitiesUnitOfWork;
            _currentUser = currentUser;
            _genericService = genericService;
            _categoriesUnitOfWork = categoriesUnitOfWork;
            _locationsUnitOfWork = locationsUnitOfWork;
            _entityUnitOfWork = entityUnitOfWork;
            _servicesUnitOfWork = servicesUnitOfWork;
            _serviceCapabilityLocationsUnitOfWork = serviceCapabilityLocationsUnitOfWork;
            _logger = logger;
        }

        #endregion

        #region Public Methods - CRUD Operations

        public async Task<OneOf<ServiceCapabilitiesForReadDto, Response>> CreateCapabilityAsync(ServiceCapabilitiesForCreateDto dto)
        {
            try
            {
                var entityId = Guid.Parse(_currentUser.GetEntityId());

                // Validate Inputs
                var validationResult = await ValidateCreateInputAsync(dto, entityId);
                if (validationResult.IsT1)
                    return validationResult.AsT1;

                // Get Category IDs from Keys
                var categoryIds = await GetCategoryIdsFromKeysAsync(dto.Categories);
                if (categoryIds.Count == 0)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Category));

                // Create Service Capability
                var serviceCapability = CreateServiceCapabilityEntityAsync(dto, entityId, categoryIds);

                // Save to Database
                var createdServiceCapability = await _serviceCapabilitiesUnitOfWork.CreateAsync(serviceCapability);

                return createdServiceCapability.Adapt<ServiceCapabilitiesForReadDto>();
            }
            catch (Exception ex)
            {
                // Log exception here
                _logger.LogError(ex, "Error occurred while creating service capability.");

                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrong);
            }
        }

        public async Task<OneOf<ServiceCapabilitiesForReadDto, Response>> GetServiceCapabilityByIdAsync(Guid id)
        {
            try
            {
                var serviceCapability = await _serviceCapabilitiesUnitOfWork.GetServiceCapabilityByIdAsync(id);

                if (serviceCapability is null)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.ServiceCapability));

                return serviceCapability;
            }
            catch (Exception ex)
            {
                // Log exception here
                _logger.LogError(ex, "Error occurred while retrieving service capability by ID.");

                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrong);
            }
        }

        public async Task<OneOf<ServiceCapabilitiesForReadDto, Response>> UpdateServiceCapabilityAsync(Guid id, ServiceCapabilitiesForUpdateDto dto)
        {
            try
            {
                var entityId = Guid.Parse(_currentUser.GetEntityId());

                // Validate Ownership and Existence
                var existingCapability = await ValidateAndGetExistingCapabilityAsync(id, entityId);
                if (existingCapability.IsT1)
                    return existingCapability.AsT1;

                // Validate Inputs
                var validationResult = await ValidateUpdateInputAsync(dto, entityId);
                if (validationResult.IsT1)
                    return validationResult.AsT1;

                // Get Category IDs from Keys
                var categoryIds = await GetCategoryIdsFromKeysAsync(dto.Categories);
                if (categoryIds.Count == 0)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Category));

                // Update Entity
                var updatedCapability = await UpdateServiceCapabilityEntityAsync(existingCapability.AsT0, dto, categoryIds);

                return updatedCapability.Adapt<ServiceCapabilitiesForReadDto>();
            }
            catch (Exception ex)
            {
                // Log exception here
                _logger.LogError(ex, "Error occurred while updating service capability.");

                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrong);
            }
        }

        public async Task<Response> DeleteServiceCapabilityAsync(Guid id)
        {
            try
            {
                var capability = await _serviceCapabilitiesUnitOfWork.ReadByIdAsync(id);

                if (capability is null)
                    return await _genericService.CreateResponse(ResponseMessages.Error,
                        ResponseMessages.NotFound(ResponseMessages.ServiceCapability));

                await _serviceCapabilitiesUnitOfWork.DeleteAsync(id);

                return await _genericService.CreateResponse(ResponseMessages.Success,
                    ResponseMessages.Deleted(ResponseMessages.ServiceCapability));
            }
            catch (Exception ex)
            {
                // Log exception here
                _logger.LogError(ex, "Error occurred while deleting service capability.");

                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrong);
            }
        }

        public async Task<List<ServiceCapabilitiesForReadDto>> GetAllServiceCapabilitiesAsync()
        {
            try
            {
                var entityId = Guid.Parse(_currentUser.GetEntityId());
                return await _serviceCapabilitiesUnitOfWork.GetAllServiceCapabilitiesAsync(entityId);
            }
            catch (Exception ex)
            {
                // Log exception here
                _logger.LogError(ex, "Error occurred while retrieving all service capabilities.");

                return new List<ServiceCapabilitiesForReadDto>();
            }
        }

        public async Task<Response> UpdateEnableOfServiceCapability(Guid id)
        {
            var entityId = Guid.Parse(_currentUser.GetEntityId());

            // Validate Ownership
            var authRec = await _serviceCapabilitiesUnitOfWork
                .IsRecordExistByExpressionAsync(c => c.Id == id && c.EntityId == entityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.ServiceCapability));

            // Get capability
            var capabilityResult = await _genericService.GetRecordExist(
                _serviceCapabilitiesUnitOfWork,
                c => c.Id == id && !c.Entity.IsHidden);

            if (capabilityResult.IsT1)
                return capabilityResult.AsT1;

            var capability = capabilityResult.AsT0;

            capability.IsEnabled = !capability.IsEnabled;
            await _serviceCapabilitiesUnitOfWork.UpdateAsync(capability);

            return await _genericService.CreateResponse(ResponseMessages.Success,
                ResponseMessages.Updated(ResponseMessages.ServiceCapability));
        }

        #endregion

        #region Public Methods - Association Operations

        public async Task<OneOf<List<ServicesForReadDto>, Response>> GetAssociatedServicesAsync(Guid capabilityId)
        {
            var entityId = Guid.Parse(_currentUser.GetEntityId());

            var capability = await _serviceCapabilitiesUnitOfWork.GetByIdWithIncludesAsync(capabilityId);
            if (capability == null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.ServiceCapability));

            var allServices = new List<ServicesForReadDto>();

            if (capability.IsApplyForAllLocations is false && !capability.ServiceCapabilityLocations.Any())
            {
                return allServices;
            }

            var categoryKeys = capability.ServiceCapabilityCategories?
                .Select(cc => cc.Category?.Key)
                .Where(k => k != null)
                .ToList() ?? new List<string>();

            var capabilityLocationIds = capability.ServiceCapabilityLocations?
                    .Select(cl => cl.LocationId)
                    .ToList();

            var categoryKeysWithChildren = await _categoriesUnitOfWork
                    .GetAllChildrenIncludingSelfAsync(new HashSet<string>(categoryKeys));

  
            var services = await _servicesUnitOfWork.ReadRecordsByExpressionAsync(s =>
                s.EntityId == entityId &&
                (s.serviceCategories.Any(sc =>
                    categoryKeysWithChildren.Contains(sc.Categories.Key))) &&
                (capability.IsApplyForAllLocations ||
                (s.ServiceLocations.Any( sl =>
                    sl.IsEnabled &&
                    capabilityLocationIds.Contains(sl.LocationId))
                ))
            );

            allServices = services.Adapt<List<ServicesForReadDto>>();

            return allServices;
        }

        public async Task<OneOf<List<LocationForReadDto>, Response>> GetAssociatedLocationsAsync(Guid capabilityId)
        {
            // ✅ Step 1: Get capability with relations
            var capability = await _serviceCapabilitiesUnitOfWork.GetAssociatedLocationsAsync(capabilityId);
            if (capability == null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.ServiceCapability));

            // ✅ Step 2: Get associated locations
            List<Locations> locations;
            List<LocationForReadDto> locationsReadDtos;

            if (capability.IsApplyForAllLocations is true)
            {
                locations = await _locationsUnitOfWork.GetLocationsByEntityId(capability.EntityId, false);
            }
            else
            {
                locations = capability.ServiceCapabilityLocations
                    .Select(l => l.Location)
                    .Distinct()
                    .ToList();
            }

            return locations.Adapt<List<LocationForReadDto>>();
        }

        public async Task<Response> AssociateCapabilitiesWithLocationAsync(Guid locationId, List<Guid> capabilitiesIds)
        {
            try
            {
                var entityId = Guid.Parse(_currentUser.GetEntityId());

                var validation = await _entityUnitOfWork.IsRecordExistByExpressionAsync(e =>
                    e.Id == entityId &&
                    e.Locations.Any(l => l.Id == locationId) &&
                    e.ServiceCapabilities.Count(sc => capabilitiesIds.Contains(sc.Id) && sc.IsEnabled) == capabilitiesIds.Count
                );

                if (!validation)
                {
                    return await _genericService.CreateResponse(ResponseMessages.Error,
                        ResponseMessages.SomethingWrong);
                }

                await _serviceCapabilityLocationsUnitOfWork.HardDeleteByLocationAsync(locationId);

                if (capabilitiesIds != null && capabilitiesIds.Any())
                {
                    var newAssociations = capabilitiesIds.Select(capabilityId => new ServiceCapabilityLocations
                    {
                        ServiceCapabilityId = capabilityId,
                        LocationId = locationId
                    }).ToList();

                    await _serviceCapabilityLocationsUnitOfWork.AddRangeAsync(newAssociations);
                }

                return await _genericService.CreateResponse(ResponseMessages.Success,
                    ResponseMessages.Updated("Location capabilities association"));
            }
            catch (Exception ex)
            {
                // Log exception here
                _logger.LogError(ex, "Error occurred while Associate Capabilities With Location.");

                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrong);
            }
        }

        #endregion

        #region Private Methods

        private async Task<OneOf<Common.Entities.ServiceCapabilities, Response>> ValidateAndGetExistingCapabilityAsync(Guid id, Guid entityId)
        {
            var existingCapability = await _serviceCapabilitiesUnitOfWork.GetByIdWithIncludesAsync(id);

            if (existingCapability is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.ServiceCapability));

            if (existingCapability.EntityId != entityId)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ServiceCapabilityDoesNotBelongToYourEntity);

            return existingCapability;
        }

        private async Task<OneOf<bool, Response>> ValidateCreateInputAsync(ServiceCapabilitiesForCreateDto dto, Guid entityId)
        {
            return await ValidateLocationsAsync(dto.Locations, entityId);
        }

        private async Task<OneOf<bool, Response>> ValidateUpdateInputAsync(ServiceCapabilitiesForUpdateDto dto, Guid entityId)
        {
            return await ValidateLocationsAsync(dto.Locations, entityId);
        }

        private async Task<OneOf<bool, Response>> ValidateLocationsAsync(List<Guid>? locations, Guid entityId)
        {
            if (locations == null || !locations.Any())
                return true;

            return await _locationsUnitOfWork.IsRecordExistByExpressionAsync(l =>
                locations.Contains(l.Id) && l.EntityId == entityId) ? true :
                await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidLocationSelected);
        }

        private async Task<List<Guid>> GetCategoryIdsFromKeysAsync(List<string> categoryKeys)
        {
            if (categoryKeys == null || !categoryKeys.Any())
                return new List<Guid>();

            return await _categoriesUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                c => categoryKeys.Contains(c.Key),
                c => c.Id);
        }

        private Common.Entities.ServiceCapabilities CreateServiceCapabilityEntityAsync(
            ServiceCapabilitiesForCreateDto dto, Guid entityId, List<Guid> categoryIds)
        {
            var serviceCapability = dto.Adapt<Common.Entities.ServiceCapabilities>();
            serviceCapability.EntityId = entityId;

            serviceCapability.ServiceCapabilityCategories = categoryIds.Select(id => new ServiceCapabilityCategories
            {
                CategoryId = id
            }).ToList();

            serviceCapability.ServiceCapabilityLocations = dto.Locations?.Select(id => new ServiceCapabilityLocations
            {
                LocationId = id
            }).ToList() ?? new List<ServiceCapabilityLocations>();

            return serviceCapability;
        }

        private async Task<Common.Entities.ServiceCapabilities> UpdateServiceCapabilityEntityAsync(
            Common.Entities.ServiceCapabilities existingCapability,
            ServiceCapabilitiesForUpdateDto dto,
            List<Guid> categoryIds)
        {
            // Update basic properties
            existingCapability.Title = dto.Title;
            existingCapability.TagTitle = dto.TagTitle;
            existingCapability.Description = dto.Description;
            existingCapability.IsApplyForAllLocations = dto.IsApplyForAllLocations;

            // Update categories
            existingCapability.ServiceCapabilityCategories.Clear();
            existingCapability.ServiceCapabilityCategories = categoryIds.Select(id => new ServiceCapabilityCategories
            {
                ServiceCapabilityId = existingCapability.Id,
                CategoryId = id
            }).ToList();

            // Update locations
            existingCapability.ServiceCapabilityLocations.Clear();
            existingCapability.ServiceCapabilityLocations = dto.Locations?.Select(id => new ServiceCapabilityLocations
            {
                ServiceCapabilityId = existingCapability.Id,
                LocationId = id
            }).ToList() ?? new List<ServiceCapabilityLocations>();

            return await _serviceCapabilitiesUnitOfWork.UpdateAsync(existingCapability);
        }

        #endregion
    }
}