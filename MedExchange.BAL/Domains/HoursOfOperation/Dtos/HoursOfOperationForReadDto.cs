namespace MedExchange.BAL.Domains.HoursOfOperation.Dtos
{
    public record HoursOfOperationForReadDto : BaseDto
    {
        public Guid Id { get; set; }
        public TimeType TimeType { get; set; }
        public DaysOfWork DayOfWork { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

    }
}