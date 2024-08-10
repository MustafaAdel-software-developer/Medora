namespace MedExchange.BAL.Domains.EntitySavedService.Contracts.Services;

public interface IEntitySavedServicesService
{
    Task<EntitySavedServicesForReadDto> SaveService(EntitySavedServicesForCreateDto dto);

    Task<List<Guid>> GetEntitySavedServicesIds(Guid entityId);

    Task<Response> UnSaveService(Guid entityId, Guid serviceId);

    Task<bool> IsSavedService(Guid entityId, Guid serviceId);
}