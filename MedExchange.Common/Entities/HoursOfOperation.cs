namespace MedExchange.Common.Entities
{
    public class HoursOfOperation : BaseEntity
    {
        public DaysOfWork DayOfWork { get; set; } // Assuming DaysOfWork is an enum with values 1-7
        public TimeType TimeType { get; set; } // Assuming TimeType is an enum with values 1-3
        public TimeSpan StartTime { get; set; } // Format: HH:mm
        public TimeSpan EndTime { get; set; } // Format: HH:mm
        public Guid LocationId { get; set; }

        //Navigation properties can be added if needed
        public Locations Location { get; set; }
    }
}
