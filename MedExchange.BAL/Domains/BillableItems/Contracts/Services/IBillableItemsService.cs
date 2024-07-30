namespace MedExchange.BAL.Domains.BillableItem.Contracts.Services
{
    public interface IBillableItemsService
    {
        Task<OneOf<List<BillableItemsForReadDto>, Response>> GetAllBillableItems(Guid entityId, SieveModel sieveModel, List<Guid>? idsToExcept, bool isExcept);

        Task<OneOf<List<BillableItemsChargeReadDto>, Response>> GetBillableItemsByIds(List<Guid> itemsIds);

        Task<OneOf<BillableItemsForReadDto, Response>> CreateBillableItem(BillableItemsForCreateDto billableItemsForCreateDto);

        Task<Response> UpdateServicesMinAndMaxValues(Guid id, BillableItemsForUpdateDto dto);

        Task<OneOf<List<ItemInServicesDto>, Response>> CheckServicesAttachedToBillableItemsTask(Guid id);
        Task<OneOf<List<BillableItemsForReadDto>, Response>> GetBillableItemsForOrderingProviders(Guid serviceId);
    }
}