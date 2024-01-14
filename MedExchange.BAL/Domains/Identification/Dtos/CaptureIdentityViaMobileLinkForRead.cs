namespace MedExchange.BAL.Domains.Identification.Dtos
{
    public record CaptureIdentityViaMobileLinkForRead
    {
        public Guid Id { get; set; }

        public string Link { get; set; }
    }
}