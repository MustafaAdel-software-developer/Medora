namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public record ImpersonatePracticeUserDto :BaseDto
    {
        public string UserId { get; set; }
        public string CurrentRefreshToken { get; set; }
    }
}
