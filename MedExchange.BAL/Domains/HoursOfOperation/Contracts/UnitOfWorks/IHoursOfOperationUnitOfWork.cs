namespace MedExchange.BAL.Domains.HoursOfOperation.Contracts.UnitOfWorks
{
    public interface IHoursOfOperationUnitOfWork : IBaseUnitOfWork<Common.Entities.HoursOfOperation>
    {
        Task<bool> AddHoursAsync(HoursOfOperationForCreateDto hoursDto);
        Task AddHoursRangeAsync(List<HoursOfOperationForCreateDto> hoursDtos);
        Task<bool> EditHoursAsync(HoursOfOperationForUpdateDto dto);
        Task<List<HoursOfOperationForReadDto>> GetByLocationAsync(Guid locationId);
        Task<List<HoursOfOperationForReadDto>> GetTimeSlotsForDayAsync(Guid locationId, DaysOfWork day, TimeType timeType);
        Task<Dictionary<DaysOfWork, List<HoursOfOperationForReadDto>>> GetHoursForCheckInPassAsync(Guid locationId);
        Task DeleteOverlappingHoursAsync(List<HoursOfOperationForCreateDto> hoursDtos);
    }
}
