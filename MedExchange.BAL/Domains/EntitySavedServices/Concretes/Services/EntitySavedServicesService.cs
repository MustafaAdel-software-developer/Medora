namespace MedExchange.BAL.Domains.EntitySavedService.Concretes.Services;

public class EntitySavedServicesService : IEntitySavedServicesService
{
    private readonly IEntitySavedServicesUnitOfWork _entitySavedServicesUnitOfWork;
    private readonly IGenericService _genericService;

    public EntitySavedServicesService(IEntitySavedServicesUnitOfWork entitySavedServicesUnitOfWork, IGenericService genericService)
    {
        _entitySavedServicesUnitOfWork = entitySavedServicesUnitOfWork;
        _genericService = genericService;
    }

    public async Task<bool> IsSavedService(Guid entityId, Guid serviceId)
    {
        var savedServiceRecord = await _entitySavedServicesUnitOfWork
            .ReadRecordByExpressionAsync(es => es.EntityId == entityId && es.ServiceId == serviceId);
        if (savedServiceRecord is null)
            return false;
        else
            return true;
    }

    public async Task<EntitySavedServicesForReadDto> SaveService(EntitySavedServicesForCreateDto dto)
    {
        var savedServiceRecord = await _entitySavedServicesUnitOfWork
           .ReadRecordWithIgnoreQueryFilterByExpressionAsync(ef => ef.EntityId == dto.EntityId && ef.ServiceId == dto.ServiceId && !ef.Entity.IsHidden && !ef.Service.Entity.IsHidden);
        var createdSaveService = new EntitySavedServices();
        if (savedServiceRecord is not null)
        {
            savedServiceRecord.IsDeleted = false;
            await _entitySavedServicesUnitOfWork.UpdateAsync(savedServiceRecord);
            return savedServiceRecord.Adapt<EntitySavedServicesForReadDto>();
        }
        else
        {
            var saveService = dto.Adapt<EntitySavedServices>();
            createdSaveService = await _entitySavedServicesUnitOfWork.CreateAsync(saveService);
        }
        return createdSaveService.Adapt<EntitySavedServicesForReadDto>();
    }

    public async Task<List<Guid>> GetEntitySavedServicesIds(Guid entityId)
    {
        return await _entitySavedServicesUnitOfWork
            .GetSelectedColumnsByConditionToListAsync(es => es.EntityId == entityId, s => s.ServiceId);
    }

    public async Task<Response> UnSaveService(Guid entityId, Guid serviceId)
    {
        var checkSavedServiceExists = await _genericService.CheckRecordExist(_entitySavedServicesUnitOfWork,
            ef => ef.EntityId == entityId && ef.ServiceId == serviceId && !ef.Entity.IsHidden && !ef.Service.Entity.IsHidden, null, false);
        if (checkSavedServiceExists is not null)
            return checkSavedServiceExists;
        var savedServiceRecord = await _entitySavedServicesUnitOfWork
            .ReadRecordByExpressionAsync(ef => ef.EntityId == entityId && ef.ServiceId == serviceId);
        await _entitySavedServicesUnitOfWork.DeleteAsync(savedServiceRecord.Id);
        return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Deleted(ResponseMessages.SavedService));
    }
}