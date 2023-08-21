namespace MedExchange.Common.Dtos.UsersDtos
{
    public record ConfirmedPhoneNumberDto
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
}