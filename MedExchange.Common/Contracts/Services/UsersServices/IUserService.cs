namespace MedExchange.Common.Contracts.Services.UsersServices
{
    public interface IUserService
    {
        Task<List<UserForReadDto>> GetAllUsers();

        Task<OneOf<UserForReadDto, Response>> GetUserById(string userId);

        Task<List<UserForReadDto>> GetUsersByIds(IEnumerable<string> userIds);

        Task<OneOf<UserForReadDto, Response>> Edit(string userId, UserSettingsForUpdateDto dto);

        Task<OneOf<UserForReadDto, Response>> EditUserPrivacy(string userId,
            UserPrivacyForUpdateDto privacyForUpdateDto);

        Task<OneOf<UserPrivacyForReadDto, Response>> GetUserPrivacy(string userId);

        Task<Response> DeleteSystemAdmin(string userId);

        Task<string> GetUserName(string userId);

        Task<OneOf<List<UserRolesForReadDto>, Response>> GetUserRoles(Guid entityId, string userId);

        Task<string> GetUserEmail(string userId);

        Task<string> GetUserImage(string userId);

        Task<List<string>> GetSystemAdminsEmails();

        Task<string> GetUserConnectionId(string userId);

        Task<OneOf<AuthResponse, Response>> CompleteRegistrationForExternalProviders(string userId, UserSettingsForUpdateDto dto, InvitationsData? invitations);

        Task<List<AdminsUsersForReadDto>> GetAllAdmins();

        Task<OneOf<Response, UserPinCodeTokenForCreateDto>> SetUserPinCode(
            UserPinCodeForCreateDto pinCodeForCreateDto);
        Task<Response> EnableOrDisableSystemAdmin(string userId, AdminUsersForUpdateDto dto);

        Task<Roles?> GetEntityUserRole(Guid entityId, string userId);

        Task<Dictionary<string, Roles?>> GetEntityUserRoles(Guid entityId, List<string> userIds);

        Task<Response> TestUserSMSNotification();

        Task<Response> TestUserEmailNotification();
        Task<Response> HandleSmsDeliveryCallbackAsync(string messageSid, string messageStatus);
    }
}