namespace Medora.Common.Identity.Authentication.Dtos
{
    public record AdminUsersForUpdateDto:BaseDto
    {
        public bool IsEnabled { get; set; }
    }
}
