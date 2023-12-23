namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public record ExistImpersonateUserInPracticeDto: BaseDto
    {
        public string CurrentRefreshToken { get; set; }
    }
}
