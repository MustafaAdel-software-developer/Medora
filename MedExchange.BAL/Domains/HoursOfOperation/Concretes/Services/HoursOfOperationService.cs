namespace MedExchange.BAL.Domains.HoursOfOperation.Concretes.Services
{
    public class HoursOfOperationService : IHoursOfOperationService
    {
        private readonly IHoursOfOperationUnitOfWork _hoursOfOperationUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly ICurrentUser _currentUser;
        private readonly ILocationsUnitOfWork _locationsUnitOfWork;


        public HoursOfOperationService(IHoursOfOperationUnitOfWork hoursOfOperationUnitOfWork,
                                       IGenericService genericService,
                                       ICurrentUser currentUser,
                                       ILocationsUnitOfWork locationsUnitOfWork)
        {
            _hoursOfOperationUnitOfWork = hoursOfOperationUnitOfWork;
            _genericService = genericService;
            _currentUser = currentUser;
            _locationsUnitOfWork = locationsUnitOfWork;
        }

        public async Task<Response> AddHoursAsync(Guid entityId, HoursOfOperationForCreateDto hoursDto)
        {
            var validation = await ValidateEntityAndLocationAsync(entityId, hoursDto.LocationId);
            if (validation is not null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrongCallSupport);

            if (hoursDto.EndTime <= hoursDto.StartTime)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.EndTimeMustBeAfterStartTime);
            }

            var hasOverlap = await HasOverlapAsync(hoursDto);

            if (hasOverlap)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.TimeOverlap);
            }

            var isAdded = await _hoursOfOperationUnitOfWork.AddHoursAsync(hoursDto);

            return isAdded
                ? await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.HoursRecorded)
                : await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrongCallSupport);
        }

        public async Task<Response> AddBulkOfHoursAsync(Guid entityId, HoursOfOperationForCreateDto dto)
        {
            var validation = await ValidateEntityAndLocationAsync(entityId, dto.LocationId);
            if (validation != null)
                return validation;

            if (dto.EndTime <= dto.StartTime)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.EndTimeMustBeAfterStartTime);

            // Days from Monday to Friday = 4 to 8 (or) from Sunday to Saturday = 3 to 9
            var daysOfOperation = dto.DayOfWork == DaysOfWork.AllWeekDays? Enumerable.Range((int)DaysOfWork.Monday, 5).Select(i => (DaysOfWork)i).ToList()
                                                                         : Enumerable.Range((int)DaysOfWork.Sunday, 7).Select(i => (DaysOfWork)i).ToList();

            // Create a list of HoursOfOperationForCreateDto for each day
            var newHours = daysOfOperation.Select(day => new HoursOfOperationForCreateDto
            {
                DayOfWork = day,
                LocationId = dto.LocationId,
                TimeType = dto.TimeType,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime
            }).ToList();

            // Delete any overlapping hours for the same location and days
            await _hoursOfOperationUnitOfWork.DeleteOverlappingHoursAsync(newHours);

            // Add the new hours to the database
            await _hoursOfOperationUnitOfWork.AddHoursRangeAsync(newHours);

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.HoursRecorded);
        }


        public async Task<Response> EditHoursAsync(Guid entityId, HoursOfOperationForUpdateDto dto)
        {
            var validation = await ValidateEntityAndLocationAsync(entityId, dto.LocationId);
            if (validation is not null)
                return validation;

            if (dto.EndTime <= dto.StartTime)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.EndTimeMustBeAfterStartTime);

            var hasOverlap = await HasOverlapAsync(dto);
            if (hasOverlap)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.TimeOverlap);
            }

            // If the validation passes, proceed with the update
            var updated = await _hoursOfOperationUnitOfWork.EditHoursAsync(dto);
            return updated
                ? await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.HoursOfOperation))
                : await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrongCallSupport);
        }


        public async Task<Dictionary<int, Dictionary<int, List<HoursOfOperationForReadDto>>>> GetStructuredHoursByLocationAsync(Guid locationId)
        {
            var days = Enum.GetValues<DaysOfWork>().Where(d => d > DaysOfWork.AllWeekDays);
            var timeTypes = Enum.GetValues<TimeType>();

            var result = days
                .ToDictionary(
                    day => (int)day,
                    day => timeTypes.ToDictionary(
                        type => (int)type,
                        type => new List<HoursOfOperationForReadDto>()
                    )
                );

            var all = await _hoursOfOperationUnitOfWork.GetByLocationAsync(locationId);

            foreach (var record in all)
            {
                var day = (int)record.DayOfWork;
                var type = (int)record.TimeType;

                result[day][type].Add(new HoursOfOperationForReadDto
                {
                    Id = record.Id,
                    DayOfWork = record.DayOfWork,
                    TimeType = record.TimeType,
                    StartTime = record.StartTime,
                    EndTime = record.EndTime
                });
            }

            return result;
        }


        public async Task<Response> DeleteHoursAsync(Guid hoursId)
        {
            var log = await _hoursOfOperationUnitOfWork.ReadByIdAsync(hoursId);
            if (log is null)
                return await _genericService.CreateResponse(ResponseMessages.Error,
                    ResponseMessages.NotFound(ResponseMessages.HoursOfOperation));

            await _hoursOfOperationUnitOfWork.DeleteAsync(hoursId);
            return await _genericService.CreateResponse(ResponseMessages.Success,
                ResponseMessages.Deleted(ResponseMessages.HoursOfOperation));
        }



        private async Task<Response?> ValidateEntityAndLocationAsync(Guid entityId, Guid locationId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());

            if (entityId != tokenEntityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var locationExists = await _locationsUnitOfWork
                .IsRecordExistByExpressionAsync(l => l.Id == locationId && l.EntityId == entityId && !l.Entity.IsHidden);

            if (!locationExists)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LocationDoesNotBelongToYourEntity);

            return null; // passed validation
        }

        private async Task<bool> HasOverlapAsync<T>(T hoursDto) where T : HoursOfOperationForCreateOrUpdateDto
        {
            Guid? recordId = hoursDto is HoursOfOperationForUpdateDto updateDto ? updateDto.Id : null;


            var existingSlots = await _hoursOfOperationUnitOfWork
                                .GetTimeSlotsForDayAsync(hoursDto.LocationId, hoursDto.DayOfWork, hoursDto.TimeType);

            var hasOverlap = existingSlots.Any(h =>
                            h.Id != recordId &&
                            (
                                (hoursDto.StartTime >= h.StartTime && hoursDto.StartTime < h.EndTime) ||
                                (hoursDto.EndTime > h.StartTime && hoursDto.EndTime <= h.EndTime) ||
                                (hoursDto.StartTime <= h.StartTime && hoursDto.EndTime >= h.EndTime)
                            ));

            return hasOverlap;
        }
    }
}
