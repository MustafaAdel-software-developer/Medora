namespace MedExchange.Common.Dtos.UsersDtos
{
    public record UserPinCodeTokenForCreateDto
    {
        public string Message { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
}