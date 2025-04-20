namespace MedExchange.BAL.Domains.SignalRCapturingSessions.Dtos
{
    public record CaptureSessionViaMobileLinkForReadDto : BaseDto
    {
        public Guid Id { get; set; }

        public string Link { get; set; }

        public string ExpiredAfterInMinitues { get; set; }
    }
}
