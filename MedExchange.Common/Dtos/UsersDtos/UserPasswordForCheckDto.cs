namespace MedExchange.Common.Dtos.UsersDtos
{
    public record UserPasswordForCheckDto
    {
        public string UserId { get; init; }
        public string Password { get; init; }
    }
}