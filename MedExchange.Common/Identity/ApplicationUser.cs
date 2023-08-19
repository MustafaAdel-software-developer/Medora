namespace MedExchange.Common.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public ApplicationUser()
        {
            EntityUsers = new HashSet<EntityUsers>();
            Identifications = new HashSet<Identifications>();
            UserNotifications = new HashSet<UserNotifications>();
        }

        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string? Suffix { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public bool IsAdmin { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsEnabled { get; set; }
        public DateTime? ExpiresAllTokensIssuedBefore { get; set; }
        public ICollection<EntityUsers> EntityUsers { get; set; }
        public ICollection<Identifications> Identifications { get; set; }
        public JoiningRequests JoiningRequest { get; set; }
        public Guid? UserImage { get; set; }
        public string? CustomerId { get; set; }
        public string? ConnectionId { get; set; } = string.Empty;
        public string? VerificationCode { get; set; }
        public DateTime VerificationCodeCreatedAt { get; set; }
        public bool ReceiveSmsMessages { get; set; } = false;
        public bool TwilioOptedIn { get; set; } = true;
        public string? PinCode { get; set; }
        public ICollection<UserNotifications> UserNotifications { get; set; }
        public RegisterationCode ?RegisterationCode { get; set; }
    }
}