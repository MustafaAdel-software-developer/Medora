namespace MedExchange.BAL.Domains.SignalRCapturingSessions.Dtos
{
    public record CaptureViaMobileForReadDto : BaseDto
    {
        public FilePropertyName IdentityTypes { get; set; }
        public TimeOnly ExpiryTime { get; set; }
        public string Token { get; set; }

    }
}
