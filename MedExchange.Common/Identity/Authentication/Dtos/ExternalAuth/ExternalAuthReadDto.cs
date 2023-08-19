namespace MedExchange.Common.Identity.Authentication.Dtos.ExternalAuth
{
    public record ExternalAuthReadDto : BaseDto
    {
        public string Email { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string FamilyName { get; set; }
        public string GivenName { get; set; }
        public string Subject { get; set; }
    }
}
