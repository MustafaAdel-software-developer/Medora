namespace MedExchange.BAL.Domains.SignalRCapturingSessions.Dtos
{
    public record PushCaptureImageDto : BaseDto
    {
        public string Image { get; set; }
        public string Side { get; set; }
    }
}
