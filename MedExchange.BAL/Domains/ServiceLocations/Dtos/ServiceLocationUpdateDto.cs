namespace MedExchange.BAL.Domain.ServiceLocations.Dtos
{
    public record ServiceLocationUpdateDto:BaseDto
    {
        public Guid ServiceId { get; set; }
        public Guid LocationId { get; set; }
        public bool IsEnabled { get; set; }

    }
}
