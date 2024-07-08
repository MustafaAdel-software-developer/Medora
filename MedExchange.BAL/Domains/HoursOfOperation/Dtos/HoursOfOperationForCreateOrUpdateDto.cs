namespace MedExchange.BAL.Domains.HoursOfOperation.Dtos
{
    public record HoursOfOperationForCreateOrUpdateDto : BaseDto
    {
        public Guid LocationId { get; set; }
        public DaysOfWork DayOfWork { get; set; }
        public TimeType TimeType { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

    }
}
