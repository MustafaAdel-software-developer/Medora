namespace MedExchange.BAL.Domains.HoursOfOperation.Concretes.UnitOfWorks
{
    public class HoursOfOperationUnitOfWork : BaseUnitOfWork<Common.Entities.HoursOfOperation>, IHoursOfOperationUnitOfWork
    {
        private readonly IHoursOfOperationRepository _repository;
        public HoursOfOperationUnitOfWork(IBaseRepository<Common.Entities.HoursOfOperation> repsitory, IHoursOfOperationRepository repository) : base(repsitory)
        {
            _repository = repository;
        }

        public async Task<bool> AddHoursAsync(HoursOfOperationForCreateDto hoursDto)
        {
            var result = await _repository.AddHoursAsync(hoursDto);
            await SaveChangesAsync();
            return result;
        }

        public async Task AddHoursRangeAsync(List<HoursOfOperationForCreateDto> hoursDtos)
        {
            await _repository.AddHoursRangeAsync(hoursDtos);
            await SaveChangesAsync();
        }

        public async Task<bool> EditHoursAsync(HoursOfOperationForUpdateDto dto)
        {
            var updated = await _repository.EditHoursAsync(dto);
            if (updated)
                await SaveChangesAsync();
            return updated;
        }

        public async Task<List<HoursOfOperationForReadDto>> GetByLocationAsync(Guid locationId)
        {
            return await _repository.GetByLocationAsync(locationId);
        }

        public async Task<List<HoursOfOperationForReadDto>> GetTimeSlotsForDayAsync(Guid locationId, DaysOfWork day, TimeType timeType)
        {
            return await _repository.GetTimeSlotsForDayAsync(locationId, day, timeType);
        }

        public async Task<Dictionary<DaysOfWork, List<HoursOfOperationForReadDto>>> GetHoursForCheckInPassAsync(Guid locationId)
        {
            return await _repository.GetHoursForCheckInPassAsync(locationId);
        }

        public async Task DeleteOverlappingHoursAsync(List<HoursOfOperationForCreateDto> hoursDtos)
        {
            await _repository.DeleteOverlappingHoursAsync(hoursDtos);
        }
    }
}