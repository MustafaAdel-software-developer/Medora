namespace MedExchange.BAL.Domains.EntityUser.Dtos
{
    public record EntityUsersForReadDto
    {
        public string ApplicationUserId { get; set; }
        public Guid EntityUserId { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public DateTime? LastCertifiedDate { get; set; }
        public bool IsCertified { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsOwner { get; set; }
        public string Email { get; set; }
        public string? UserImage { get; set; }
        public bool IsProvider { get; set; }
        public bool? IsInvitedAsAProvider { get; set; }
    }
}