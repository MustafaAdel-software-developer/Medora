namespace MedExchange.BAL.Domains.Service.Concretes.Service;

public class ServiceService : IServiceService
{
    private readonly IGenericService _genericService;
    private readonly IServicesUnitOfWork _servicesUnitOfWork;
    private readonly ILocationsUnitOfWork _locationsUnitOfWork;
    private readonly IAddressesUnitOfWork _addressesUnitOfWork;
    private readonly IEntityUnitOfWork _entityUnitOfWork;
    private readonly IEntitySavedServicesService _entitySavedServicesService;
    private readonly IEntityService _entityService;
    private readonly IFileService _fileService;
    private readonly IServiceLocationsService _serviceLocationsService;
    private readonly IServiceLocationsUnitOfWork _serviceLocationsUnitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IBillableItemsUnitOfWork _billableItemsUnitOfWork;
    private readonly IBaseUnitOfWork<ServiceBillableItems> _serviceBillableItemsUnitOfWork;
    private readonly IBaseUnitOfWork<ServiceCategories> _serviceCategoriesUnitOfWork;
    private readonly ICategoriesUnitOfWork _categoriesUnitOfWork;
    private readonly IEntitySettingsUnitOfWork _entitySettingsUnitOfWork;

    public ServiceService(IServicesUnitOfWork servicesUnitOfWork,
        IGenericService genericService,
        IServiceLocationsUnitOfWork serviceLocationsUnitOfWork,
        ILocationsUnitOfWork locationsUnitOfWork,
        IAddressesUnitOfWork addressesUnitOfWork,
        IEntityUnitOfWork entityUnitOfWork,
        IEntitySavedServicesService entitySavedServicesService,
        IEntityService entityService,
        IFileService fileService,
        IServiceLocationsService serviceLocationsService,
        ICurrentUser currentUser,
        IBillableItemsUnitOfWork billableItemsUnitOfWork,
        IBaseUnitOfWork<ServiceBillableItems> serviceBillableItemsUnitOfWork,
        IBaseUnitOfWork<ServiceCategories> serviceCategoriesUnitOfWork, ICategoriesUnitOfWork categoriesUnitOfWork, IEntitySettingsUnitOfWork entitySettingsUnitOfWork)
    {
        _servicesUnitOfWork = servicesUnitOfWork;
        _genericService = genericService;
        _locationsUnitOfWork = locationsUnitOfWork;
        _addressesUnitOfWork = addressesUnitOfWork;
        _entityUnitOfWork = entityUnitOfWork;
        _entitySavedServicesService = entitySavedServicesService;
        _entityService = entityService;
        _fileService = fileService;
        _serviceLocationsService = serviceLocationsService;
        _serviceLocationsUnitOfWork = serviceLocationsUnitOfWork;
        _currentUser = currentUser;
        _billableItemsUnitOfWork = billableItemsUnitOfWork;
        _serviceBillableItemsUnitOfWork = serviceBillableItemsUnitOfWork;
        _serviceCategoriesUnitOfWork = serviceCategoriesUnitOfWork;
        _categoriesUnitOfWork = categoriesUnitOfWork;
        _entitySettingsUnitOfWork = entitySettingsUnitOfWork;
    }

    public async Task<OneOf<List<ServiceLocationsForReadDto>, Response>> AssignServiceLocations(ServiceLocationsForCreateDto dto)
    {
        var entityId = Guid.Empty;
        var checkServiceExists = await _genericService.CheckRecordExist(_servicesUnitOfWork,
            s => s.Id == dto.ServiceId, null, false);
        if (checkServiceExists is not null)
            return checkServiceExists;
        entityId = await _servicesUnitOfWork.GetEntityIdByServiceId(dto.ServiceId);
        var entityLocations = await _locationsUnitOfWork.GetLocationsIdByEntityId(entityId);
        var serviceLocations = new List<ServiceLocations>();
        foreach (var location in dto.LocationId)
        {
            var checkLocationExists = await _genericService.CheckRecordExist(_locationsUnitOfWork,
               s => s.Id == location, null, false);
            if (checkLocationExists is not null)
                return checkLocationExists;
            if (!entityLocations.Contains(location))
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LocationDoesNotBelongToYourEntity);
            var serviceLocation = new ServiceLocations();
            serviceLocation.ServiceId = dto.ServiceId;
            serviceLocation.LocationId = location;
            serviceLocations.Add(serviceLocation);
        }
        var createdServiceLocations = await _serviceLocationsService.AddRangeAsync(serviceLocations);
        return await GetServiceLocations(dto.ServiceId);
    }

    public async Task<OneOf<FindServicesForReadDto, Response>> GetAllServices(SieveModel sieveModel, FiltersForReadDto filtersForReadDto)
    {
        var entityId = Guid.Parse(_currentUser.GetEntityId());

        var services = await _serviceLocationsUnitOfWork.GetFindServicesLocation(sieveModel, filtersForReadDto, null);

        var servicesForRead = await GetServiceFeesAndIsSavedFlag(services.ServicesForRead, entityId);

        return new FindServicesForReadDto
        {
            Services = servicesForRead,
            Count = services.Count
        };
    }

    public async Task<OneOf<FindServicesForReadDto, Response>> GetEntitySavedServices(Guid entityId, SieveModel sieveModel, FiltersForReadDto filtersForReadDto)
    {
        var loggedEntityId = Guid.Parse(_currentUser.GetEntityId());
        filtersForReadDto.IsSavedService = true;

        var checkEntityExists = await _genericService.CheckRecordExist(_entityUnitOfWork, s => s.Id == entityId, null, false);
        if (checkEntityExists is not null)
            return checkEntityExists;

        var services = await _serviceLocationsUnitOfWork.GetFindServicesLocation(sieveModel, filtersForReadDto, entityId);
        //var servicesForRead = await GetServiceFeesAndIsSavedFlag(services.ServicesForRead, loggedEntityId);

        return new FindServicesForReadDto
        {
            Services = services.ServicesForRead,
            Count = services.Count
        };
    }

    public async Task<OneOf<Response, Guid>> CreateServiceWizard(Guid entityId, ServicesForCreateDto dto)
    {
        var checkEntityExists = await _genericService.CheckRecordExist(_entityUnitOfWork,
                    e => e.Id == entityId && !e.IsHidden, null, false);
        if (checkEntityExists is not null)
            return checkEntityExists;

        var entityLocations = await _locationsUnitOfWork.GetLocationsIdByEntityId(entityId);
        var entityPrincipalAddressId = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == entityId, e => e.EntityPrincipalAddressId);
        var entityPrincipalLocationId = await _locationsUnitOfWork.GetSelectedColumnsByCondition(l => l.AddressId == entityPrincipalAddressId, l => l.Id);
        // Validate and collect Locations
        var serviceLocationsIds = new HashSet<Guid>();
        foreach (var serviceLocationId in dto.Locations)
        {
            if (serviceLocationId == entityPrincipalLocationId)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.EntityPrincipalCanNotBeSelected);

            if (!entityLocations.Contains(serviceLocationId))
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidLocationSelected);
            serviceLocationsIds.Add(serviceLocationId);
        }

        var serviceRulesLocationsIds = new HashSet<Guid>();
        if (dto.RulesLocations is not null)
        {
            if (dto.RulesLocations.Count > 0)
            {
                foreach (var serviceLocationId in dto.RulesLocations)
                {
                    if (serviceLocationId == entityPrincipalLocationId)
                        return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.EntityPrincipalCanNotBeSelected);
                    if (!entityLocations.Contains(serviceLocationId))
                        return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidLocationSelected);
                    serviceRulesLocationsIds.Add(serviceLocationId);
                }
                serviceRulesLocationsIds.ExceptWith(serviceLocationsIds);
            }
        }
        // Validate and collect Billables
        var serviceBillablesIds = new HashSet<Guid>(dto.Billables ?? new List<Guid>());

        if (serviceBillablesIds.Count > 0)
        {
            var allRecordsMatch = await _billableItemsUnitOfWork
                .IsRecordExistByExpressionAsync(b => serviceBillablesIds.Contains(b.Id) && b.EntityId != entityId);

            if (allRecordsMatch)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidBillableSelected);
        }

        var serviceRulesBillablesIds = new HashSet<Guid>();
        if (dto.RulesBillables is not null && dto.RulesBillables.Count > 0)
        {
            foreach (var serviceBillableId in dto.RulesBillables)
            {
                serviceRulesBillablesIds.Add(serviceBillableId);
            }
            serviceRulesBillablesIds.ExceptWith(serviceBillablesIds);

            if (serviceRulesBillablesIds.Count > 0)
            {
                var isAllRecordsMatch = await _billableItemsUnitOfWork
                    .IsRecordExistByExpressionAsync(b => b.EntityId != entityId && serviceRulesBillablesIds.Contains(b.Id));
                if (isAllRecordsMatch)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidBillableSelected);
            }
        }
        //validate and collect Categories
        var serviceCategoriesIds = new HashSet<Guid>();
        if (dto.Categories is not null)
        {
            if (dto.Categories.Count > 0)
            {
                //select all categories id based on their keys
                var serviceCategoryIds = await _categoriesUnitOfWork.GetSelectedColumnsByConditionToListAsync(c => dto.Categories.Contains(c.Key), c => c.Id);
                foreach (var serviceCategoryId in serviceCategoryIds)
                {
                    serviceCategoriesIds.Add(serviceCategoryId);
                }
            }
        }

        var service = new Services
        {
            Name = dto.Name,
            ServiceJson = dto.ServiceJson,
            Description = dto.Description,
            EntityId = entityId,
            IsTemplate = dto.IsTemplate,
            IsEnabled = true,
            ServiceType = dto.ServiceType,
            SendCheckInPass = dto.SendCheckInPass,
            InternalOnly = dto.InternalOnly
        };

        var createdService = await _servicesUnitOfWork.CreateAsync(service);

        var serviceLocations = new List<ServiceLocations>();
        foreach (var location in serviceLocationsIds)
        {
            var serviceLocation = new ServiceLocations
            {
                LocationId = location,
                ServiceId = createdService.Id,
                IsEnabled = true,
                IsDefault = true
            };
            serviceLocations.Add(serviceLocation);
        }
        if (serviceRulesLocationsIds is not null)
        {
            if (serviceRulesLocationsIds.Count > 0)
            {
                foreach (var location in serviceRulesLocationsIds)
                {
                    var serviceLocation = new ServiceLocations
                    {
                        LocationId = location,
                        ServiceId = createdService.Id,
                        IsDefault = false,
                        IsEnabled = true
                    };
                    serviceLocations.Add(serviceLocation);
                }
            }
        }

        await _serviceLocationsUnitOfWork.AddRangeAsync(serviceLocations);

        // Add logic for Billables and RulesBillables
        var serviceBillables = new List<ServiceBillableItems>();
        foreach (var billable in serviceBillablesIds)
        {
            var serviceBillable = new ServiceBillableItems
            {
                BillableItemId = billable,
                ServiceId = createdService.Id,
            };
            serviceBillables.Add(serviceBillable);
        }

        if (serviceRulesBillablesIds is not null && serviceRulesBillablesIds.Count > 0)
        {
            foreach (var billable in serviceRulesBillablesIds)
            {
                var serviceBillable = new ServiceBillableItems
                {
                    BillableItemId = billable,
                    ServiceId = createdService.Id,
                    IsDefault = false,
                };
                serviceBillables.Add(serviceBillable);
            }
        }

        if (serviceBillables.Count > 0)
            await _serviceBillableItemsUnitOfWork.AddRangeAsync(serviceBillables);

        var serviceCategories = new List<ServiceCategories>();
        foreach (var category in serviceCategoriesIds)
        {
            var serviceCategory = new ServiceCategories
            {
                CategoryId = category,
                ServiceId = createdService.Id
            };
            serviceCategories.Add(serviceCategory);
        }
        await _serviceCategoriesUnitOfWork.AddRangeAsync(serviceCategories);

        return service.Id;
    }

    public async Task<Response> UpdateServiceWizard(Guid serviceId, ServiceWizardUpdateDto dto)
    {
        var serviceResult = await _genericService
            .CheckRecordExist(_servicesUnitOfWork, s => s.Id == serviceId && !s.Entity.IsHidden && s.Entity.IsRenderingEnabled, null, false);
        if (serviceResult is not null)
            return serviceResult;

        var service = await _servicesUnitOfWork.ReadByIdAsync(serviceId);
        var entityId = service.EntityId;
        var entityLocations = await _locationsUnitOfWork.GetLocationsIdByEntityId(entityId);
        var entityPrincipalAddressId = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == entityId, e => e.EntityPrincipalAddressId);
        var entityPrincipalLocationId = await _locationsUnitOfWork.GetSelectedColumnsByCondition(l => l.AddressId == entityPrincipalAddressId, l => l.Id);
        // Validate and collect Locations
        var newServiceLocationIds = new HashSet<Guid>(dto.Locations);
        var newRulesLocationIds = new HashSet<Guid>(dto.RulesLocations ?? new List<Guid>());

        foreach (var serviceLocationId in newServiceLocationIds.Concat(newRulesLocationIds))
        {
            if (serviceLocationId == entityPrincipalLocationId)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.EntityPrincipalCanNotBeSelected);

            if (!entityLocations.Contains(serviceLocationId))
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidLocationSelected);
        }

        // Validate and collect Billables
        var newServiceBillableIds = new HashSet<Guid>(dto.Billables ?? new List<Guid>());
        var newRulesBillableIds = new HashSet<Guid>(dto.RulesBillables ?? new List<Guid>());
        var newServiceCategoryIds = new List<Guid>();
        var newServiceCategoriesKeys = new HashSet<string>(dto.Categories ?? new List<string>());

        var combinedBillableIds = newServiceBillableIds.Concat(newRulesBillableIds).ToHashSet();

        if (combinedBillableIds.Count > 0)
        {
            var allRecordsMatch = await _billableItemsUnitOfWork
                .IsRecordExistByExpressionAsync(b => combinedBillableIds.Contains(b.Id) && b.EntityId != entityId);

            if (allRecordsMatch)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidBillableSelected);
        }

        // Retrieve existing service locations,billables and categories
        var existingServiceLocations = await _serviceLocationsUnitOfWork.GetSelectedColumnsByConditionToListAsync(sl => sl.ServiceId == service.Id, sl => new { sl.IsDefault, sl.LocationId });
        var existingServiceBillables = await _serviceBillableItemsUnitOfWork.GetSelectedColumnsByConditionToListAsync(sb => sb.ServiceId == service.Id, sb => new { sb.BillableItemId, sb.IsDefault });

        var existingLocationIds = existingServiceLocations.Where(sl => sl.IsDefault).Select(sl => sl.LocationId).ToHashSet();
        var existingRulesLocationIds = existingServiceLocations.Where(sl => !sl.IsDefault).Select(sl => sl.LocationId).ToHashSet();

        var existingBillableIds = existingServiceBillables.Select(sb => sb.BillableItemId).ToHashSet();
        var existingRulesBillableIds = existingServiceBillables.Where(sb => !sb.IsDefault).Select(sb => sb.BillableItemId).ToHashSet();

        var existingServiceCategoriesIds = await _serviceCategoriesUnitOfWork.GetSelectedColumnsByConditionToListAsync(sc => sc.ServiceId == service.Id, sc => sc.CategoryId);

        // Determine locations to add and remove
        var locationsToAdd = newServiceLocationIds.Except(existingLocationIds).ToList();
        var locationsToRemove = existingLocationIds.Except(newServiceLocationIds).ToList();

        var rulesLocationsToAdd = newRulesLocationIds.Except(existingRulesLocationIds).ToList();
        var rulesLocationsToRemove = existingRulesLocationIds.Except(newRulesLocationIds).ToList();

        // Determine billables to add and remove
        var billablesToAdd = newServiceBillableIds.Except(existingBillableIds).ToList();
        var billablesToRemove = existingBillableIds.Except(newServiceBillableIds).ToList();

        var rulesBillablesToAdd = newRulesBillableIds.Except(existingRulesBillableIds).ToList();
        var rulesBillablesToRemove = existingRulesBillableIds.Except(newRulesBillableIds).ToList();
        //Determine categories to add and remove
        if (newServiceCategoriesKeys.Count != 0)
        {
            newServiceCategoryIds =
               await _categoriesUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                   c => newServiceCategoriesKeys.Contains(c.Key), c => c.Id);
        }
        var categoriesToAdd = newServiceCategoryIds.Except(existingServiceCategoriesIds).ToList();
        var categoriesToRemove = existingServiceCategoriesIds.Except(newServiceCategoryIds).ToList();

        // Remove old locations,billables and categories
        if (locationsToRemove.Any())
            await _serviceLocationsUnitOfWork.DeleteRecordByExpression(sl => sl.ServiceId == service.Id && locationsToRemove.Contains(sl.LocationId));
        if (rulesLocationsToRemove.Any())
            await _serviceLocationsUnitOfWork.DeleteRecordByExpression(sl => sl.ServiceId == service.Id && rulesLocationsToRemove.Contains(sl.LocationId));

        if (billablesToRemove.Any())
            await _serviceBillableItemsUnitOfWork.DeleteRecordByExpression(sb => sb.ServiceId == service.Id && billablesToRemove.Contains(sb.BillableItemId));
        if (rulesBillablesToRemove.Any())
            await _serviceBillableItemsUnitOfWork.DeleteRecordByExpression(sb => sb.ServiceId == service.Id && rulesBillablesToRemove.Contains(sb.BillableItemId));
        if (categoriesToRemove.Any())
            await _serviceCategoriesUnitOfWork.DeleteRecordByExpression(sc => sc.ServiceId == service.Id && categoriesToRemove.Contains(sc.CategoryId));

        // Add new locations,billables and categories
        var serviceLocationsToAdd = new List<ServiceLocations>();
        var serviceBillablesToAdd = new List<ServiceBillableItems>();
        var serviceCategoriesToAdd = new List<ServiceCategories>();

        foreach (var location in locationsToAdd)
        {
            if (!(existingLocationIds.Concat(existingRulesLocationIds)).Contains(location))
            {
                var serviceLocation = new ServiceLocations
                {
                    LocationId = location,
                    ServiceId = service.Id,
                    IsDefault = true,
                    IsEnabled = true
                };
                serviceLocationsToAdd.Add(serviceLocation);
            }
        }

        foreach (var location in rulesLocationsToAdd)
        {
            if (!(existingLocationIds.Concat(existingRulesLocationIds)).Contains(location) && !locationsToAdd.Contains(location))
            {
                var serviceLocation = new ServiceLocations
                {
                    LocationId = location,
                    ServiceId = service.Id,
                    IsDefault = false,
                    IsEnabled = true
                };
                serviceLocationsToAdd.Add(serviceLocation);
            }
        }

        foreach (var billable in billablesToAdd)
        {
            var serviceBillable = new ServiceBillableItems
            {
                BillableItemId = billable,
                ServiceId = service.Id,
                IsDefault = true
            };
            serviceBillablesToAdd.Add(serviceBillable);
        }

        foreach (var billable in rulesBillablesToAdd)
        {
            var serviceBillable = new ServiceBillableItems
            {
                BillableItemId = billable,
                ServiceId = service.Id,
                IsDefault = false
            };
            serviceBillablesToAdd.Add(serviceBillable);
        }
        foreach (var category in categoriesToAdd)
        {
            var serviceCategory = new ServiceCategories
            {
                CategoryId = category,
                ServiceId = service.Id
            };
            serviceCategoriesToAdd.Add(serviceCategory);
        }
        if (serviceCategoriesToAdd.Any())
            await _serviceCategoriesUnitOfWork.AddRangeAsync(serviceCategoriesToAdd);

        if (serviceLocationsToAdd.Any())
            await _serviceLocationsUnitOfWork.AddRangeAsync(serviceLocationsToAdd);

        if (serviceBillablesToAdd.Any())
            await _serviceBillableItemsUnitOfWork.AddRangeAsync(serviceBillablesToAdd);

        // Update service details
        service.Name = dto.Name;
        service.ServiceJson = dto.ServiceJson;
        service.Description = dto.Description;
        service.ServiceType = dto.ServiceType;
        service.SendCheckInPass = dto.SendCheckInPass;
        service.InternalOnly = dto.InternalOnly;
        await _servicesUnitOfWork.UpdateAsync(service);

        return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Service));
    }

    public async Task<LandingPageServicesForReadDto> GetLandingPageServices(SieveModel sieveModel, string searchState)
    {
        if (searchState is null)
        {
            var results = await _servicesUnitOfWork.GetLandingServices(sieveModel);
            var filtredModel = new SieveModel();
            filtredModel.Filters = sieveModel.Filters;
            filtredModel.Sorts = sieveModel.Sorts;
            var count = await _servicesUnitOfWork.GetLandingPageServicesCountByFilterQuery(filtredModel);
            foreach (var result in results)
            {
                result.EntityName = await _entityService.GetEntityName(result.EntityId);
                if (result?.Entity?.EntityImage is not null)
                {
                    var entityImageResult = _fileService.GetFileAsync((Guid)result.Entity.EntityImage).Result;
                    if (entityImageResult.IsT0)
                        result.EntityImage = entityImageResult.AsT0;
                }
            }

            return new LandingPageServicesForReadDto
            {
                Services = results,
                Count = count
            };
        }
        var filtredProperty = string.Empty;
        var countServicesByState = 0;
        var servicesByStates = new List<ServicesBySatateForReadDto>();
        var model = new SieveModel();
        if (sieveModel.Filters is not null)
        {
            filtredProperty = sieveModel.Filters;
            string pattern = @"@=\*(\w+)";
            var searchValue = string.Empty;
            Match match = Regex.Match(filtredProperty, pattern);
            if (match.Success)
                searchValue = match.Groups[1].Value;
            model = sieveModel;
            model.Filters = $"(Services.Name|Services.Entity.Name)@=*{searchValue},State@=*{searchState}";
        }
        else
        {
            model = sieveModel;
            model.Filters = $"State@=*{searchState}";
        }
        servicesByStates = await _serviceLocationsUnitOfWork.GetServicesLocation(model);
        foreach (var result in servicesByStates)
        {
            result.EntityName = await _entityService.GetEntityName(result.EntityId);
            if (result?.Entity?.EntityImage is not null)
            {
                var entityImageResult = _fileService.GetFileAsync((Guid)result.Entity.EntityImage).Result;
                if (entityImageResult.IsT0)
                    result.EntityImage = entityImageResult.AsT0;
            }
            result.ServiceStates.Add(searchState);
        }
        var countModel = new SieveModel();
        countModel.Filters = model.Filters;
        countServicesByState = await _serviceLocationsUnitOfWork.GetServiceCountByStates(countModel);
        return new LandingPageServicesForReadDto
        {
            Services = servicesByStates.Adapt<List<LandingServicesForReadDto>>(),
            Count = countServicesByState
        };
    }

    public async Task<OneOf<EntityServicesForReadDto, Response>> EditEnableService(Guid serviceId, bool isEnabled)
    {
        var result = await _genericService.GetRecordExist(_servicesUnitOfWork, e => e.Id == serviceId && !e.Entity.IsHidden);
        if (result.IsT1) return result.AsT1;

        var service = result.AsT0;
        service.IsEnabled = isEnabled;
        var updatedService = await _servicesUnitOfWork.UpdateAsync(service);
        return updatedService.Adapt<EntityServicesForReadDto>();
    }

    public async Task<ServicesForReadDto> GetServiceData(Guid serviceId)
    {
        var result = await _servicesUnitOfWork.GetServiceData(serviceId);
        result.EntityName = await _entityService.GetEntityName(result.EntityId);
        result.DoingBusinessAsName = await _entityService.GetDBAName(result.EntityId);
        if (result?.Entity?.EntityImage is not null)
        {
            var entityImageResult = _fileService.GetFileAsync((Guid)result.Entity.EntityImage).Result;
            if (entityImageResult.IsT0)
                result.EntityImage = entityImageResult.AsT0;
        }

        return result;
    }

    public async Task<OneOf<List<ServiceLocationsForReadDto>, Response>> GetServiceLocations(Guid serviceId)
    {
        var checkServiceExists = await _genericService.CheckRecordExist(_servicesUnitOfWork,
                s => s.Id == serviceId, null, false);
        if (checkServiceExists is not null)
            return checkServiceExists;
        var serviceLocations = await _serviceLocationsService.GetLocationsIdsByServiceId(serviceId);
        var serviceLocationDtos = new List<ServiceLocationsForReadDto>();

        foreach (Guid serviceLocation in serviceLocations)
        {
            var locationName = await _locationsUnitOfWork.GetLocationName(serviceLocation);
            var addressId = await _locationsUnitOfWork.GetAddressIdByLocationId(serviceLocation);
            var addressData = await _addressesUnitOfWork.GetAddressDetailsByAddressIdAsync(addressId);
            var serviceLocationId = await _serviceLocationsService.GetServiceLocationIdByLocationId(serviceLocation);
            var serviceLocationDto = new ServiceLocationsForReadDto();
            serviceLocationDto.ServiceLocationId = serviceLocationId;
            serviceLocationDto.Name = locationName;
            serviceLocationDto.Address = addressData.Adapt(serviceLocationDto.Address);
            serviceLocationDtos.Add(serviceLocationDto);
        }
        return serviceLocationDtos;
    }

    public async Task<Response> CheckServiceAttachedToOrders(Guid id)
    {
        var entityId = Guid.Parse(_currentUser.GetEntityId());
        var checkAuthorizedRec = await _servicesUnitOfWork
            .IsRecordExistByExpressionAsync(b => b.Id == id && b.EntityId == entityId);
        if (!checkAuthorizedRec)
            return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

        var isServiceAttachedToOrders = await _servicesUnitOfWork.GetSelectedColumnsByCondition(s => s.Id == id, s => s.Orders.Any());
        if (isServiceAttachedToOrders)
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ServiceAttachedToOrders);

        return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Success);
    }

    public async Task<EntitySavedServicesForReadDto> SaveService(EntitySavedServicesForCreateDto dto)
      => await _entitySavedServicesService.SaveService(dto);

    public async Task<Response> UnSaveService(Guid entityId, Guid serviceId)
      => await _entitySavedServicesService.UnSaveService(entityId, serviceId);

    public async Task<Response> BulkDeleteServicesAsync(List<Guid> servicesIds)
    {
        bool recordsExist = await _servicesUnitOfWork.CheckIdsExistAsync(servicesIds);
        if (!recordsExist) return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Service));

        await _servicesUnitOfWork.DeleteRange(servicesIds);

        return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Deleted(ResponseMessages.Service));
    }

    public async Task<Response> BulkUpdateServicesAsync(BulkUpdateServicesDto dto)
    {
        var entityId = _currentUser.GetEntityId();
        foreach (var item in dto.ServicesIds)
        {
            var checkServiceExist = await _servicesUnitOfWork
              .ReadRecordByExpressionAsync(s => s.Id == item && s.EntityId == Guid.Parse(entityId) && !s.Entity.IsHidden && s.Entity.IsApproved && s.Entity.IsRenderingEnabled);
            if (checkServiceExist is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.CannotPublishTheService);
        }
        var services = new List<Services>();
        foreach (var serviceId in dto.ServicesIds)
        {
            var service = await _servicesUnitOfWork
                .ReadRecordByExpressionAsync(s => s.Id == serviceId && s.EntityId == Guid.Parse(entityId));
            service.IsPublished = dto.IsPublished;
            services.Add(service);
        }
        await _servicesUnitOfWork.UpdateRangeAsync(services);
        return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Service));
    }

    // Retrieves the service wizard DTO for the given service ID,
    // enriched with entity settings and practice charge details.
    public async Task<OneOf<ServiceWizardForReadDto, Response>> GetServiceWizard(Guid serviceId)
    {
        // Step 1: Validate the service exists and its associated entity is valid
        var serviceResult = await _genericService.CheckRecordExist(
            _servicesUnitOfWork,
            s => s.Id == serviceId && !s.Entity.IsHidden && s.Entity.IsRenderingEnabled,
            null,
            false
        );

        if (serviceResult is not null)
            return serviceResult;

        // Step 2: Fetch the service wizard base object
        var serviceWizard = await _servicesUnitOfWork.GetServiceWizard(serviceId);

        // Step 3: Get current user's entity ID and the service's entity ID
        var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
        var serviceEntityId = serviceWizard.EntityId;

        // Step 4: Get global entity settings related to practice charges
        var entitySettings = await _entitySettingsUnitOfWork.GetGlobalPracticeLimit(serviceEntityId);
        serviceWizard.EntitySettings = entitySettings;

        // Step 5: Load charges based on whether the token entity owns the service
        var practiceCharge = await _entityUnitOfWork.GetSelectedColumnsByCondition(
            e => e.Id == serviceEntityId,
            e => new PracticeChargeDto
            {
                Fees = tokenEntityId == serviceEntityId ? e.InternalPracticeFees : e.Fees,
                ServiceChargeCapacity = e.ServiceChargeCapacity,
                SupplyFees = e.SupplyFees,
                BillableItemsDefaultFees = e.BillableItemsDefaultFees
            }
        );
        
        // Step 6: Assign charge info to the wizard DTO
        serviceWizard.Fees = practiceCharge.Fees;
        serviceWizard.SupplyFees = practiceCharge.SupplyFees;
        serviceWizard.BillableItemsDefaultFees = practiceCharge.BillableItemsDefaultFees;
        serviceWizard.ServiceChargeCapacity = practiceCharge.ServiceChargeCapacity;

        return serviceWizard;
    }


    private async Task<bool> IsSavedService(Guid entityId, Guid serviceId)
        => await _entitySavedServicesService.IsSavedService(entityId, serviceId);

    private async Task<List<ServicesForReadDto>> GetServiceFeesAndIsSavedFlag(List<ServicesForReadDto> servicesForReadDto, Guid entityId)
    {
        var entitySavedServicesIds = await _entitySavedServicesService.GetEntitySavedServicesIds(entityId);

        foreach (var result in servicesForReadDto)
        {
            //PracticeChargeDto entityDetails;
            //if (entityId == result.EntityId)
            //    entityDetails = await _entityUnitOfWork
            //        .GetSelectedColumnsByCondition(o => o.Id == entityId, o => new PracticeChargeDto
            //        {
            //            Fees = o.InternalPracticeFees,
            //            ServiceChargeCapacity = o.ServiceChargeCapacity
            //        });
            //else
            //    entityDetails = await _entityUnitOfWork
            //        .GetSelectedColumnsByCondition(o => o.Id == result.EntityId, o => new PracticeChargeDto { Fees = o.Fees, ServiceChargeCapacity = o.ServiceChargeCapacity });
            //result.Fees = entityDetails.Fees;
            result.IsSavedService = entitySavedServicesIds.Contains(result.Id);
        }

        return servicesForReadDto;
    }
}