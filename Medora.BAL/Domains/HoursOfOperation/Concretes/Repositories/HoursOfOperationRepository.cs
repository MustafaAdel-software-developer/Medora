public class HoursOfOperationRepository : BaseRepository<HoursOfOperation>, IHoursOfOperationRepository
{
    public HoursOfOperationRepository(ApplicationDbContext dbContext) : base(dbContext)
    {

    }

    public async Task<bool> AddHoursAsync(HoursOfOperationForCreateDto hoursDto)
    {
        var record = new HoursOfOperation
        {
            DayOfWork = hoursDto.DayOfWork,
            TimeType = hoursDto.TimeType,
            StartTime = hoursDto.StartTime,
            EndTime = hoursDto.EndTime,
            LocationId = hoursDto.LocationId,
        };

        if(await _table.AddAsync(record) == null)
            return false;

        return true;

    }

    public async Task AddHoursRangeAsync(List<HoursOfOperationForCreateDto> hoursDtos)
    {
        var entities = hoursDtos.Select(dto => new HoursOfOperation
        {
            DayOfWork = dto.DayOfWork,
            LocationId = dto.LocationId,
            TimeType = dto.TimeType,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime
        }).ToList();

        await _table.AddRangeAsync(entities);
    }

    public async Task<bool> EditHoursAsync(HoursOfOperationForUpdateDto dto)
    {
        var existing = await _table.FirstOrDefaultAsync(h => h.Id == dto.Id);
        if (existing == null)
            return false;

        // Update
        existing.StartTime = dto.StartTime;
        existing.EndTime = dto.EndTime;

        return true;
    }

    public async Task<List<HoursOfOperationForReadDto>> GetByLocationAsync(Guid locationId)
    {
        var records = await _table
                        .Where(h => h.LocationId == locationId && h.DayOfWork > DaysOfWork.AllWeekDays)
                        .OrderBy(h => h.DayOfWork)
                        .ThenBy(h => h.TimeType)
                        .ThenBy(h => h.StartTime)
                        .ToListAsync();
        return records.Adapt<List<HoursOfOperationForReadDto>>();
    }

    public async Task<List<HoursOfOperationForReadDto>> GetTimeSlotsForDayAsync(Guid locationId, DaysOfWork day, TimeType timeType)
    {
        var slots = await _table
            .Where(h => h.LocationId == locationId && h.DayOfWork == day && h.TimeType == timeType)
            .ToListAsync();

        return slots.Adapt<List<HoursOfOperationForReadDto>>();
    }

    public async Task<Dictionary<DaysOfWork, List<HoursOfOperationForReadDto>>> GetHoursForCheckInPassAsync(Guid locationId)
    {
        var all = await _table
            .Where(h => h.LocationId == locationId)
            .ToListAsync();

        var grouped = all
            .Where(h => h.DayOfWork != DaysOfWork.AllWeekDays)
            .GroupBy(h => h.DayOfWork)
            .ToDictionary(
                g => g.Key,
                g =>
                {
                    var walkIn = g.Where(h => h.TimeType == TimeType.WalkInHours).ToList();
                    if (walkIn.Any())
                        return walkIn.Adapt<List<HoursOfOperationForReadDto>>();

                    var normal = g.Where(h => h.TimeType == TimeType.NormalHours).ToList();
                    return normal.Adapt<List<HoursOfOperationForReadDto>>();
                });

        // Ensure all 7 days exist in the dictionary
        foreach (DaysOfWork day in Enum.GetValues(typeof(DaysOfWork)).Cast<DaysOfWork>().Where(d => d != DaysOfWork.AllWeekDays))
        {
            if (!grouped.ContainsKey(day))
                grouped[day] = new List<HoursOfOperationForReadDto>();
        }

        return grouped;
    }

    public async Task DeleteOverlappingHoursAsync(List<HoursOfOperationForCreateDto> hoursDtos)
    {
        if (hoursDtos == null || !hoursDtos.Any())
            return;
        // Retrieve all potential matches
        var locationIds = hoursDtos.Select(x => x.LocationId).ToHashSet();
        var days = hoursDtos.Select(x => x.DayOfWork).ToHashSet();
        var types = hoursDtos.Select(x => x.TimeType).ToHashSet();

        var possibleMatches = await _table
            .Where(h => locationIds.Contains(h.LocationId)
                     && days.Contains(h.DayOfWork)
                     && types.Contains(h.TimeType))
            .ToListAsync();


        // Filter out overlapping hours
        var overlappingIds = possibleMatches
            .Where(existing => hoursDtos.Any(dto =>
                dto.LocationId == existing.LocationId &&
                dto.DayOfWork == existing.DayOfWork &&
                dto.TimeType == existing.TimeType &&
                dto.StartTime < existing.EndTime &&
                dto.EndTime > existing.StartTime
            ))
            .Select(h => h.Id)
            .ToList();

        // Delete the overlapping hours
        await DeleteRangeAsync(overlappingIds);
    }
}