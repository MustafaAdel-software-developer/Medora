namespace MedExchange.Common.Identity
{
    public class AuthResponse
    {
        [JsonIgnore]
        public string UserId { get; set; }
        public bool EntityExist { get; set; }

        [JsonIgnore]
        public bool InvittionExist { get; set; }

        public string Message { get; set; }

        [JsonIgnore]
        public string Status { get; set; }

        public string? Errors { get; set; }
        public bool IsAuthenticated { get; set; }
        [JsonIgnore]
        public string FirstName { get; set; }

        [JsonIgnore]
        public string LastName { get; set; }

        [JsonIgnore]
        public string MiddleName { get; set; }

        public string Email { get; set; }
        public bool IsNew { get; set; }
        public bool IsCompletedRegister { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime? AccessTokenExpiresAt { get; set; }
        public DateTime? RefreshTokenExpiresAt { get; set; }
        public UserJourneyForReadDto? UserJourney { get; set; }
        public bool IsInvitedAsAProvider { get; set; }
        public string RegisterationReturnLink { get; set; }

        public Roles? EntityUserRole { get; set; }

        public DashboardView? LastDashboardView { get; set; }
    }
}