namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public record ImpersonatePracticeUserReadDto : BaseDto
    {
        public AuthResponse AuthResponse { get; set; }
        public bool IsAdmin { get; set; }
    }
}
