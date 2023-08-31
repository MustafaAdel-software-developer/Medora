public interface IEmailService
{
    Task<bool> SendEmail(EmailSender message, ToType toType = ToType.User);

    Task<OneOf<AuthResponse, Response>> SendEmailConfirmation(AuthResponse response);

    Task<AuthResponse> SendPasswordResetAsync(string email, bool isAdmin);

    Task<Response> InviteStaff(List<string> staffEmail, InvitationsData dto, string entityName);

    Task<Response> InviteSystemAdmin(string systemAdminEmail, Guid invitationId);

    Task<Response> SendMailToAdmins(SendMailFromLandingPageDto mailFromLandingPageDto);

    Task<GlobalInfo> GetGlobalInfo();
}