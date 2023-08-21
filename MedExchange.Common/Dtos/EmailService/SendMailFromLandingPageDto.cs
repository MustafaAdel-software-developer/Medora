namespace MedExchange.Common.Dtos.EmailService
{
    public record SendMailFromLandingPageDto : BaseDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Message { get; set; }
    }
}