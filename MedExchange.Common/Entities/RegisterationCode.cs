namespace MedExchange.Common.Entities
{
    public class RegisterationCode : BaseEntity
    {
        public string Code { get; set; }
        public bool IsUsed { get; set; }
        public DateTime? UsedAt { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}