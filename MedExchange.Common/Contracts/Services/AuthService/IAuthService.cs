namespace MedExchange.Common.Contracts.Services.AuthService
{
    public interface IAuthService
    {
        Task<OneOf<AuthResponse, Response>> RegisterAsync(RegisterDto dto, InvitationsData? invitations);

        Task AuditLogForRegister(ApplicationUser user, string entityId, bool isInvitation);

        Task<AuthResponse> GenerateJwtToken(Func<ApplicationUser, Guid, bool, bool, string, Task<List<Claim>>> createTokenClaims, ApplicationUser user,
           Guid entityId, bool isNew, bool isCompletedRegister, string? impersonatedBy, bool isNewProviderInvite);

        Task<List<Claim>> CreateTokenClaims(ApplicationUser user, Guid entityId, bool isNew, bool isCompletedRegister, string? impersonatedBy);

        Task<OneOf<AuthResponse, Response>> Login(TokenRequestDto dto, bool isSysAdmin);

        Task<OneOf<AuthResponse, Response>> GetEntityToken(Guid entityId, DashboardView dashboardView);

        Task<OneOf<AuthResponse, Response>> RefreshToken(Guid EntityId, RefreshTokenDto dto);

        Task<OneOf<AuthResponse, Response>> ResetPassword(ResetPasswordDto resetPassword, bool isAdmin);

        Task<AuthResponse> SendPasswordRecoveryEmail(string email, bool isAdmin);

        Task<OneOf<AuthResponse, Response>> SendEmailConfirmationAsync(AuthResponse result);

        Task<OneOf<AuthResponse, Response>> LogOut(RefreshTokenDto dto);

        Task<OneOf<AuthResponse, Response>> ExternalLogin(ExternalAuthDto dto, InvitationsData? invitations);

        Task<Response> InviteSystemAdmin(string email);

        Task<OneOf<Response, string>> UpdateSystemAdinInvitationStatus(Status invitationStatus, string email);

        Task<OneOf<AuthResponse, Response>> RegisterSystemAdminAsync(SystemAdminRegisterDto dto);

        Task<Response> SendPhoneNumberConfirmationCode(PhoneNumbersConfirmationDto dto);

        public string GenerateMiniJwtToken(string orderId);

        public string GenerateAuthHash(string providerId);

        Task<Response> ChangePassword(ChangePasswordDto dto);

        Task ExpireAllRefreshTokens(string userId);

        Task<OneOf<ConfirmedPhoneNumberDto, Response>> VerifyPhoneNumber(VerifyPhoneNumbersDto dto);

        Task<string> RegenerateRegisterCode();

        Task<string> GetOrGenerateRegistrationCode();
        
        Task<string> CreateUniqueCode();
    }
}