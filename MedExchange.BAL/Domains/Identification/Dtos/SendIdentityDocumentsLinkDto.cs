namespace MedExchange.BAL.Domains.Identification.Dtos
{
    public record SendIdentityDocumentsLinkDto
    {
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public Guid IdentifierId { get; set; }
    }
}
