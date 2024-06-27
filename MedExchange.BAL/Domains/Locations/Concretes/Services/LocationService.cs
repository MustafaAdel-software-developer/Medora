namespace MedExchange.BAL.Domains.Location.Concretes.Services
{
    public class LocationService : ILocationService
    {
        private readonly IGenericService _genericService;
        private readonly ILocationsUnitOfWork _unitOfWork;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly IAddressesUnitOfWork _addressesUnitOfWork;
        private readonly IServicesUnitOfWork _servicesUnitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IServiceLocationsUnitOfWork _serviceLocationsUnitOfWork;

        public LocationService(IGenericService genericService, ILocationsUnitOfWork unitOfWork,
            IEntityUnitOfWork entityUnitOfWork, IAddressesUnitOfWork addressesUnitOfWork, IServicesUnitOfWork servicesUnitOfWork, ICurrentUser currentUser, IServiceLocationsUnitOfWork serviceLocationsUnitOfWork)
        {
            _genericService = genericService;
            _unitOfWork = unitOfWork;
            _entityUnitOfWork = entityUnitOfWork;
            _addressesUnitOfWork = addressesUnitOfWork;
            _servicesUnitOfWork = servicesUnitOfWork;
            _currentUser = currentUser;
            _serviceLocationsUnitOfWork = serviceLocationsUnitOfWork;
        }

        public async Task<OneOf<LocationForReadDto, Response>> CreateEntityLocation(Guid entityId, LocationForCreateDto locationDto)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            if (entityId != tokenEntityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsHidden, ResponseMessages.Entity, false);
            if (result is not null) return result;

            var address = locationDto.Address.Adapt<Addresses>();
            var createdAddressId = (await _addressesUnitOfWork.CreateAsync(address)).Id;
            var createdLocation = await CreateLocation(entityId, locationDto, createdAddressId);
            return await CreateLocationReadDto(createdLocation);
        }

        public async Task<OneOf<List<LocationForReadDto>, Response>> GetLocationsDetailsByIds(List<Guid> ids)
        {
            var result = await _unitOfWork.CheckIdsExistAsync(ids);
            if (!result) return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Location));
            return await _unitOfWork.GetLocationsDetailsByIds(ids);
        }

        public async Task<OneOf<List<LocationForReadDto>, Response>> GetServiceEnabledLocations(List<Guid> ids, Guid serviceId)
        {
            var result = await _unitOfWork.CheckIdsExistAsync(ids);
            if (!result) return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Location));

            var locations = await _unitOfWork.GetLocationsDetailsByIds(ids);
            var locationsIsEnabled = await _serviceLocationsUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                sl => locations.Select(l => l.Id).Contains(sl.LocationId) && sl.ServiceId == serviceId,
                sl => new { sl.LocationId, sl.IsEnabled });

            var entityId = Guid.Parse(_currentUser.GetEntityId());

            var enabledStatusDict = locationsIsEnabled.ToDictionary(sl => sl.LocationId, sl => sl.IsEnabled);

            var filteredLocations = locations.Where(l =>
                (!enabledStatusDict.ContainsKey(l.Id) || enabledStatusDict[l.Id]) && l.IsEnabled
            ).ToList();
            
            foreach (var location in filteredLocations)
            {
                location.Capabilities = await _unitOfWork.GetServiceMatchingCapabilities(entityId, location.Id, serviceId);
            }
            return filteredLocations;
        }
        public async Task<OneOf<List<LocationForReadDto>, Response>> GetAllServiceLocations(List<Guid> ids, Guid serviceId)
        {
            var entityIdSecurityCheck = await _unitOfWork.GetSelectedColumnsByCondition(l => ids.Contains(l.Id), i => i.EntityId);
            if (entityIdSecurityCheck != Guid.Parse(_currentUser.GetEntityId()))
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var result = await _unitOfWork.CheckIdsExistAsync(ids);
            if (!result) return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Location));

            var locations = await _unitOfWork.GetLocationsDetailsByIds(ids);
            var serviceLocations = await _serviceLocationsUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                sl => sl.ServiceId == serviceId,
                sl => new {
                    Id = sl.LocationId,
                    IsEnabled = sl.Locations.IsEnabled ? sl.IsEnabled : false,
                });
            foreach (var location in locations)
            {
                var matchingServiceLocation = serviceLocations.FirstOrDefault(sl => sl.Id == location.Id);
                if (matchingServiceLocation != null)
                    location.IsEnabled = matchingServiceLocation.IsEnabled;
            }

            return locations;
        }

        public async Task<OneOf<List<LocationServicesReadDto>, Response>> GetLocationServices(Guid locationId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _unitOfWork
                .IsRecordExistByExpressionAsync(l => l.Id == locationId && l.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            var result = await _genericService.CheckRecordExist(_unitOfWork, e => e.Id == locationId, null, false);
            if (result is not null)
                return result;

            var entityServices = await _servicesUnitOfWork.ReadRecordsByExpressionAsync(s => s.EntityId == tokenEntityId && !s.IsTemplate);
            var locationInServices = new List<LocationServicesReadDto>();
            if (entityServices is not null)
            {
                foreach (var entityService in entityServices)
                {
                    if (entityService.ServiceJson.Contains(locationId.ToString()))
                    {
                        var locationInService = new LocationServicesReadDto();
                        locationInService.Name = entityService.Name;
                        locationInService.Id = entityService.Id;
                        locationInService.Description = entityService.Description;
                        locationInService.IsEnabled = await _serviceLocationsUnitOfWork.GetSelectedColumnsByCondition(sl => sl.ServiceId == entityService.Id && sl.LocationId == locationId, sl => sl.IsEnabled);
                        locationInServices.Add(locationInService);
                    }
                }
            }
            return locationInServices;
        }

        public async Task<OneOf<Response, List<ItemInServicesDto>>> DeleteEntityLocation(Guid id)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _unitOfWork
                .IsRecordExistByExpressionAsync(l => l.Id == id && l.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            var result = await _unitOfWork.IsRecordExistByExpressionAsync(l => l.Id == id && !l.Entity.IsHidden);
            if (result is false) return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Location));
            var entityServices = await _servicesUnitOfWork.ReadRecordsByExpressionAsync(s => s.EntityId == tokenEntityId);
            var locationInServices = new List<ItemInServicesDto>();
            if (entityServices is not null)
            {
                foreach (var entityService in entityServices)
                {
                    if (entityService.ServiceJson.Contains(id.ToString()))
                    {
                        var locationInService = new ItemInServicesDto();
                        locationInService.Name = entityService.Name;
                        locationInService.Id = entityService.Id;
                        locationInService.IsTemplate = entityService.IsTemplate;
                        locationInServices.Add(locationInService);
                    }
                }
            }
            if (locationInServices.Count > 0)
                return locationInServices;
            var deletedLocation = await _unitOfWork.DeleteAsync(id);
            var addressId = deletedLocation.AddressId;
            await _addressesUnitOfWork.DeleteAsync(addressId);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Deleted(ResponseMessages.Location));
        }

        public async Task<OneOf<List<LocationForReadDto>, Response>> GetLocationsByEntityId(Guid entityId,Guid? serviceId, bool isEnabled)
        {          

            var result = await _genericService.GetRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsHidden);
            if (result.IsT1) return result.AsT1;

            var entity = result.AsT0;

            var locations = await _unitOfWork.GetLocationsByEntityId(entityId, isEnabled);
            var locationsReadDtos = await MapLocationsToReadDtos(locations);
            
            // Add capabilities for each location
            foreach (var location in locationsReadDtos)
            {
                location.Capabilities = await _unitOfWork.GetLocationCapabilities(entityId, location.Id);
            }
            
            if (serviceId is not null)
            {
                if(serviceId != Guid.Empty)
                {
                    var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
                    var authRec = await _servicesUnitOfWork
                        .IsRecordExistByExpressionAsync(s => s.Id == serviceId && s.EntityId == tokenEntityId);
                    if (!authRec)
                        return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
                }
                var serviceLocations = await _serviceLocationsUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                sl => sl.ServiceId == serviceId,
                sl => new {
                    Id = sl.LocationId,
                    IsEnabled = sl.Locations.IsEnabled ? sl.IsEnabled : false,
                });
                foreach (var location in locationsReadDtos)
                {
                    var matchingServiceLocation = serviceLocations.FirstOrDefault(sl => sl.Id == location.Id);
                    if (matchingServiceLocation != null)
                        location.IsEnabled = matchingServiceLocation.IsEnabled;
                }
            }
            return locationsReadDtos;
        }

        public async Task<OneOf< Response, List<ItemInServicesDto>>> UpdateEnableOfEntityLocation(Guid id, bool isForced)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _unitOfWork
                .IsRecordExistByExpressionAsync(l => l.Id == id && l.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            var locationResult = await _genericService.GetRecordExist(_unitOfWork, l => l.Id == id && !l.Entity.IsHidden);
            if (locationResult.IsT1) return locationResult.AsT1;
            var location = locationResult.AsT0;

            var entityId = Guid.Parse(_currentUser.GetEntityId());
            var entityServices = await _servicesUnitOfWork.ReadRecordsByExpressionAsync(s => s.EntityId == entityId);
            if (entityServices is not null)
            {
                var locationInServices = new List<ItemInServicesDto>();
                foreach (var entityService in entityServices)
                {
                    if (entityService.ServiceJson.Contains(id.ToString()))
                    {
                        var locationInService = new ItemInServicesDto();
                        locationInService.Name = entityService.Name;
                        locationInService.Id = entityService.Id;
                        locationInService.IsTemplate = entityService.IsTemplate;
                        locationInServices.Add(locationInService);
                    }
                }
                if (locationInServices.Count > 0)
                {
                    var servicesIds = locationInServices.Select(l => l.Id).ToList();
                    var locationServices = await _serviceLocationsUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                        sl => sl.LocationId == id && servicesIds.Contains(sl.ServiceId),
                        sl => sl);
                    if (location.IsEnabled && !isForced && locationServices.Any(l => l.IsEnabled))
                    {
                        var disabledLocationIds = locationServices
                                .Where(l => !l.IsEnabled)
                                .Select(l => l.ServiceId)
                                .ToList();

                        locationInServices.RemoveAll(ls => disabledLocationIds.Contains(ls.Id));
                        return locationInServices;
                    }
                    var missingServiceIds = servicesIds.Except(locationServices.Select(ls => ls.ServiceId)).ToList();
                    if (missingServiceIds.Count > 0)
                    {
                        var newServiceLocations = missingServiceIds.Select(serviceId => new ServiceLocations
                        {
                            LocationId = id,
                            ServiceId = serviceId,
                            IsDefault = false,
                            IsEnabled = !location.IsEnabled
                        }).ToList();

                        await _serviceLocationsUnitOfWork.AddRangeAsync(newServiceLocations);
                    }
                }
            }

            location.IsEnabled = !location.IsEnabled;
            var updatedLocation = await _unitOfWork.UpdateAsync(location);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Location));
        }

        public async Task<OneOf<LocationForReadDto, Response>> UpdateEntityLocation(Guid id, LocationForUpdateDto dto)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _unitOfWork
                .IsRecordExistByExpressionAsync(l => l.Id == id && l.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            var locationResult = await _genericService.GetRecordExist(_unitOfWork, l => l.Id == id && !l.Entity.IsHidden);
            if (locationResult.IsT1) return locationResult.AsT1;

            var location = locationResult.AsT0;
            var updatedAddress = await UpdateLocationAddress(location, dto);
            location.Name = dto.Name;
            var updatedLocation = await _unitOfWork.UpdateAsync(location);

            var locationReadDto = new LocationForReadDto()
            {
                Id = updatedLocation.Id,
                Address = updatedAddress.Adapt<AddressesForReadDto>(),
                Name = updatedLocation.Name,
            };
            return locationReadDto;
        }

        private async Task<Locations> CreateLocation(Guid entityId, LocationForCreateDto dto, Guid createdAddressId)
        {
            var location = new Locations
            {
                AddressId = createdAddressId,
                EntityId = entityId,
                Name = dto.Name,
            };
            return await _unitOfWork.CreateAsync(location);
        }

        private async Task<LocationForReadDto> CreateLocationReadDto(Locations createdLocation)
        {
            var createdAddress = await _addressesUnitOfWork.ReadByIdAsync(createdLocation.AddressId);
            var locationReadDto = createdLocation.Adapt<LocationForReadDto>();
            locationReadDto.Address = createdAddress.Adapt<AddressesForReadDto>();
            return locationReadDto;
        }

        private async Task<List<LocationForReadDto>> MapLocationsToReadDtos(List<Locations> locations)
        {
            var locationsReadDtos = new List<LocationForReadDto>();

            foreach (var location in locations)
            {
                var address = await _addressesUnitOfWork.ReadByIdAsync(location.AddressId);
                var locationReadDto = location.Adapt<LocationForReadDto>();
                locationReadDto.Address = address.Adapt<AddressesForReadDto>();
                locationsReadDtos.Add(locationReadDto);
            }

            return locationsReadDtos;
        }

        private async Task<Addresses> UpdateLocationAddress(Locations location, LocationForUpdateDto dto)
        {
            var addressId = location.AddressId;
            var address = await _addressesUnitOfWork.ReadByIdAsync(addressId);
            dto.Address.Adapt(address);
            address.Id = addressId;
            return await _addressesUnitOfWork.UpdateAsync(address);
        }
    }
}