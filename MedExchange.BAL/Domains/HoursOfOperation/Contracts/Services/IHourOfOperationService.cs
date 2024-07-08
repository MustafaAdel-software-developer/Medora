namespace MedExchange.BAL.Domains.HoursOfOperation.Contracts.Services
{
    public interface IHoursOfOperationService
    {
        Task<Response> AddHoursAsync(Guid entityId, HoursOfOperationForCreateDto hoursDto);
        Task<Response> AddBulkOfHoursAsync(Guid entityId, HoursOfOperationForCreateDto dto);
        Task<Dictionary<int, Dictionary<int, List<HoursOfOperationForReadDto>>>> GetStructuredHoursByLocationAsync(Guid locationId);
        Task<Response> EditHoursAsync(Guid entityId, HoursOfOperationForUpdateDto dto);
        Task<Response> DeleteHoursAsync(Guid hoursId);
    }
}