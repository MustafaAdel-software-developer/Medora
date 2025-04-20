namespace MedExchange.BAL.Domains.SignalRCapturingSessions.Dtos
{
    public record SendCaptureViaMobileLinkDto : BaseDto
    {
        public LinkType SendTo { get; set; }

        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public Guid SessionId { get; set; }
        public FilePropertyName FilePropertyName { get; set; }
    }
}
