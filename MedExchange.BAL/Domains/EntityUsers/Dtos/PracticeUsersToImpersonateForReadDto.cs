namespace MedExchange.BAL.Domains.EntityUser.Dtos
{
    public record PracticeUsersToImpersonateForReadDto : BaseDto
    {
        public string FullName { get; set;}
        public string UserId { get; set;}
    }
}
