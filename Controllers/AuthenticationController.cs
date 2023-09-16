namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGenericService _genericService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserJourneyService _userJourneyService;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWork;
        private readonly IJoiningRequestsUnitOfWork _joiningRequestsUnitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IServiceProvider _serviceProvider;
        private readonly IUserNotificationsService _userNotificationsService;

        public AuthenticationController(IAuthService authService, UserManager<ApplicationUser> userManager,
            IGenericService genericService, IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment, ApplicationDbContext dbContext, IEntityUserUnitOfWorks entityUserUnitOfWork,
            IUserService userService, IJoiningRequestsUnitOfWork joiningRequestsUnitOfWork,
            IUserJourneyService userJourneyService, ICurrentUser currentUser, IServiceProvider serviceProvider, IUserNotificationsService userNotificationsService)
        {
            _authService = authService;
            _userManager = userManager;
            _genericService = genericService;
            _httpContextAccessor = httpContextAccessor;
            _webHostEnvironment = webHostEnvironment;
            _dbContext = dbContext;
            _entityUserUnitOfWork = entityUserUnitOfWork;
            _userService = userService;
            _joiningRequestsUnitOfWork = joiningRequestsUnitOfWork;
            _userJourneyService = userJourneyService;
            _currentUser = currentUser;
            _serviceProvider = serviceProvider;
            _userNotificationsService = userNotificationsService;
        }

        /// <summary>
        /// Registers a user.
        /// </summary>
        /// <param name="dto">The registration data.</param>
        /// <returns>
        /// If registration is successful, returns an HTTP 200 OK response along with an email confirmation.
        /// If registration fails, returns an HTTP 400 Bad Request with details of the error.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("RegisterAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterDto dto, [FromQuery] InvitationsData? invitations)
        {
            var result = await _authService.RegisterAsync(dto, invitations);
            if (result.IsT0)
            {
                var authResult = result.AsT0;
                var emailResult = await _authService.SendEmailConfirmationAsync(authResult);
                if (emailResult.IsT1)
                    return BadRequest(emailResult.AsT1);
                var emailSuccess = emailResult.AsT0;
                return authResult.EntityExist is true && authResult.InvittionExist is true ? Ok(authResult) : Ok(emailSuccess);
            }
            return BadRequest(result.AsT1);
        }

        /// <summary>
        /// Completes the registration process for a user with the specified userId, using the provided user settings.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <param name="dto">The user settings for update DTO.</param>
        /// <returns>
        /// 200 OK if the registration process was completed successfully, along with the updated user settings.
        /// 400 Bad Request if the request was invalid or the registration process could not be completed, along with an error message.
        /// </returns>
        [HttpPut("CompleteRegistration/{userId}"), Authorize, AuthorizeUserData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CompleteRegistration(string userId, UserSettingsForUpdateDto dto, [FromQuery] InvitationsData? invitations)
        {
            var result = await _userService.CompleteRegistrationForExternalProviders(_currentUser.GetUserId(), dto, invitations);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Confirms a user's email address using a confirmation token.
        /// </summary>
        /// <param name="userId">The user's unique identifier.</param>
        /// <param name="token">The email confirmation token.</param>
        /// <returns>
        /// If the email confirmation is successful, redirects to a success page.
        /// If the provided user ID or token is invalid, returns an HTTP 400 Bad Request with an error message.
        /// If the confirmation fails, returns an HTTP 400 Bad Request with a failure message.
        /// </returns>
        //[ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpGet("ConfirmEmail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status302Found)]
        public async Task<IActionResult> ConfirmEmail(string email, string token)
        {
            if (email is null || token is null)
                return BadRequest(await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidEmailConfirmationUrl));
            var user = await _userManager
                .Users
                .Where(u => u.Email == email && !u.IsAdmin)
                .SingleOrDefaultAsync();
            if (user is null)
                return BadRequest(await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.User)));
            if (user.EmailConfirmed)
                return BadRequest(await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.EmailAlreadyConfirmed));
            var result = new IdentityResult();

            if (token.Length == 6 && token.All(char.IsDigit))
            {
                if (user.VerificationCode == token && DateTime.UtcNow - user.VerificationCodeCreatedAt <= TimeSpan.FromHours(24))
                {
                    user.EmailConfirmed = true;
                    await _userManager.UpdateAsync(user);
                    return await HandleConfirmEmailResult(result, user, false);
                }
                else
                    return BadRequest(await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotVerifiedEmail));
            }
            else
                return BadRequest(await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.Invalid));
        }

        /// <summary>
        /// Resends a confirmation email to the user.
        /// </summary>
        /// <remarks>
        /// This endpoint allows users to request a resend of the confirmation email.
        /// If the email is successfully sent, it will return a success status (200 OK).
        /// If there is an issue with the request or sending the email, it will return a bad request status (400 Bad Request).
        /// </remarks>
        /// <param name="dto">The data transfer object (DTO) containing user information.</param>
        /// <returns>
        /// Returns a response indicating the status of the email confirmation request.
        /// If the request is successful, it returns a 200 OK status with the confirmation response.
        /// If the request is unsuccessful, it returns a 400 Bad Request status with an error response.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("ReSendConfirmationEmail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ReSendConfirmationEmail([FromBody] ReSendConfirmationEmailDto dto)
        {
            await _genericService.ValidateDto(dto);
            var authResponse = dto.Adapt<AuthResponse>();
            var result = await _authService.SendEmailConfirmationAsync(authResponse);
            if (result.IsT1)
                return BadRequest(result.AsT1);
            var authResult = result.AsT0;
            return authResult.Status == ResponseMessages.PendingConfirmEmail ? Ok(authResult) : BadRequest(authResult);
        }

        /// <summary>
        /// Retrieves an authentication token based on the provided credentials.
        /// </summary>
        /// <param name="dto">The token request data containing user credentials.</param>
        /// <returns>
        /// If authentication is successful, returns an HTTP 200 OK response with the authentication token.
        /// If authentication fails, returns an HTTP 400 Bad Request with an error message.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("Login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Login([FromBody] TokenRequestDto dto)
        {
            var result = await _authService.Login(dto, false);
            return HandleResult(result, null);
        }

        /// <summary>
        /// Endpoint for System Admin login.
        /// </summary>
        /// <param name="dto">The TokenRequestDto containing login credentials.</param>
        /// <returns>
        /// 200 OK if the login is successful, along with a token.
        /// 400 Bad Request if the login credentials are invalid.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("SystemAdminLogin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SystemAdminLogin([FromBody] TokenRequestDto dto)
        {
            var result = await _authService.Login(dto, true);
            return HandleResult(result, null);
        }

        /// <summary>
        /// Endpoint to retrieve a token for accessing a specific entity's dashboard view.
        /// </summary>
        /// <param name="entityId">The unique identifier of the entity.</param>
        /// <param name="dashboardView">The dashboard view to access.</param>
        /// <returns>
        /// 200 OK with the token if successful.
        /// 400 Bad Request if the request is invalid.
        /// NotFound if the entity record is not found.
        /// </returns>
        [HttpPost("GetToken/{entityId}/{dashboardView}"), Authorize, AuthorizeEntityToken]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetToken(Guid entityId, DashboardView dashboardView)
        {
            var result = await _authService.GetEntityToken(entityId, dashboardView);
            var lastUserRecord = await _userJourneyService.GetLastRecord(entityId);
            if (lastUserRecord.IsT0)
                return HandleResult(result, lastUserRecord.AsT0);
            return NotFound(lastUserRecord.AsT1);
        }

        /// <summary>
        /// Refreshes an authentication token using a valid refresh token.
        /// </summary>
        /// <param name="dto">The request data containing the refresh token.</param>
        /// <returns>
        /// If the token refresh is successful, returns an HTTP 200 OK response with a new authentication token.
        /// If the refresh token is invalid or expired, returns an HTTP 400 Bad Request with an error message.
        /// </returns>
        [HttpPost("RefreshToken/{entityId}"), AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RefreshToken(Guid entityId, [FromBody] RefreshTokenDto dto)
        {
            await _genericService.ValidateDto(dto);
            var result = await Task.Run(async () =>
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
                    return await authService.RefreshToken(entityId, dto);
                }
            });
            return HandleResult(result, null);
        }

        /// <summary>
        /// Initiates the password recovery process by sending a recovery email to the specified email address.
        /// </summary>
        /// <param name="email">The email address associated with the user's account.</param>
        /// <returns>
        /// If the recovery email is sent successfully, returns an HTTP 200 OK response.
        /// If the provided email address is invalid or if the email sending fails, returns an HTTP 400 Bad Request.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("ForgotPassword")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ForgotPassword([Required] string email)
        {
            var result = await _authService.SendPasswordRecoveryEmail(email, false);
            return result.Status == ResponseMessages.Error ? BadRequest(result) : Ok(result);
        }

        /// <summary>
        /// Initiates the password recovery process by sending a recovery email to the specified system admin email address.
        /// </summary>
        /// <param name="email">The email address associated with the user's account.</param>
        /// <returns>
        /// If the recovery email is sent successfully, returns an HTTP 200 OK response.
        /// If the provided email address is invalid or if the email sending fails, returns an HTTP 400 Bad Request.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("SystemAdminForgotPassword")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> SystemAdminForgotPassword([Required] string email)
        {
            var result = await _authService.SendPasswordRecoveryEmail(email, true);
            return result.Status == ResponseMessages.Error ? BadRequest(result) : Ok(result);
        }

        /// <summary>
        /// Initiates the password reset process by sending a password recovery email to the specified email address.
        /// </summary>
        /// <param name="email">The email address associated with the user's account.</param>
        /// <returns>
        /// If the password recovery email is successfully sent, returns an HTTP 200 OK response.
        /// If the provided email address is invalid or if the email sending fails, returns an HTTP 400 Bad Request response.
        /// </returns>
        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet("ResetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ResetPassword(string token, string email, bool isAdmin)
        {
            if (isAdmin)
                return Redirect($"{Routes.ResetAdminPasswordPage(_webHostEnvironment)}?token={token}&email={email}");
            else
                return Redirect($"{Routes.ResetPasswordPage(_webHostEnvironment)}?token={token}&email={email}");
        }

        /// <summary>
        /// Changes the password for a user.
        /// </summary>
        /// <remarks>
        /// This endpoint allows a user to change their password by providing the necessary details in the request body.
        /// </remarks>
        /// <param name="changePassword">The data transfer object containing the information required to change the password.</param>
        /// <returns>
        /// A response with status code 200 (OK) if the password was changed successfully,
        /// or a response with status code 400 (Bad Request) if the password change failed.
        /// </returns>
        /// <response code="200">Password changed successfully.</response>
        /// <response code="400">Password change failed due to validation errors or other issues.</response>
        [HttpPut("ChangePassword")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto changePassword)
        {
            var result = await _authService.ChangePassword(changePassword);
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Resets a user's password based on the provided reset password data.
        /// </summary>
        /// <param name="resetPassword">The data containing the user's new password and reset token.</param>
        /// <returns>
        /// If the password reset is successful, returns an HTTP 200 OK response with a new authentication token.
        /// If the reset password operation fails, returns an HTTP 400 Bad Request with an error message.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("ResetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPassword)
        {
            var result = await _authService.ResetPassword(resetPassword, false);
            return HandleResult(result, null);
        }

        /// <summary>
        /// Resets a user's password based on the provided reset password data.
        /// </summary>
        /// <param name="resetPassword">The data containing the user's new password and reset token.</param>
        /// <returns>
        /// If the password reset is successful, returns an HTTP 200 OK response with a new authentication token.
        /// If the reset password operation fails, returns an HTTP 400 Bad Request with an error message.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("SystemAdminResetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SystemAdminResetPassword(ResetPasswordDto resetPassword)
        {
            var result = await _authService.ResetPassword(resetPassword, true);
            return HandleResult(result, null);
        }

        /// <summary>
        /// Logs a user out of their authenticated session.
        /// </summary>
        /// <returns>
        /// If the logout is successful, returns an HTTP 200 OK response.
        /// If the logout operation fails, returns an HTTP 400 Bad Request with an error message.
        /// </returns>
        [Authorize]
        [HttpPost("LogOut")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> LogOut(RefreshTokenDto dto)
        {
            var result = await _authService.LogOut(dto);
            return HandleResult(result, null);
        }

        /// <summary>
        /// Handles external login requests.
        /// </summary>
        /// <param name="dto">The data transfer object containing external authentication information.</param>
        /// <returns>
        /// - If the external login is successful, returns an HTTP 200 OK response with authentication data.
        /// - If the external login fails, returns an HTTP 400 Bad Request response with error information.
        /// </returns>

        [HttpPost("ExternalLogin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ExternalLogin([FromBody] ExternalAuthDto dto, [FromQuery] InvitationsData? invitations)
        {
            var result = await _authService.ExternalLogin(dto, invitations);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Endpoint to invite a user to become a System Administrator.
        /// </summary>
        /// <param name="email">The email address of the user to invite.</param>
        /// <returns>
        /// 200 OK if the invitation is successful, along with the invitation details.
        /// 400 Bad Request if the email address is invalid or the invitation fails.
        /// </returns>
        [HttpPost("InviteSystemAdmin")]
        [Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> InviteSystemAdmin(string email)
        {
            var result = await _authService.InviteSystemAdmin(email);
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Endpoint to update the invitation status of a System Administrator.
        /// </summary>
        /// <param name="status">The new status for the invitation.</param>
        /// <param name="email">The email address of the System Administrator.</param>
        /// <returns>
        /// 200 OK if the status is successfully updated, along with the updated invitation details.
        /// 400 Bad Request if the status update fails.
        /// </returns>
        [AllowAnonymous]
        [HttpPut("UpdateSystemAdminInvitationStatus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateSystemAdminInvitationStatus(Status status, string email)
        {
            var result = await _authService.UpdateSystemAdinInvitationStatus(status, email);
            if (result.IsT0)
            {
                if (result.AsT0.Status == ResponseMessages.Success)
                    return Ok(result.AsT0);
                else
                    return BadRequest(result.AsT0);
            }
            else
                return Ok(result.AsT1);
        }

        /// <summary>
        /// Endpoint to register a new System Administrator asynchronously.
        /// </summary>
        /// <param name="dto">The SystemAdminRegisterDto containing registration information.</param>
        /// <returns>
        /// 200 OK if the registration is successful, along with the authentication result.
        /// 400 Bad Request if the registration fails, along with the error message.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("RegisterSystemAdminAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegisterSystemAdminAsync([FromBody] SystemAdminRegisterDto dto)
        {
            var result = await _authService.RegisterSystemAdminAsync(dto);
            if (result.IsT0)
            {
                var authResult = result.AsT0;
                return Ok(authResult);
            }
            return BadRequest(result.AsT1);
        }

        /// <summary>
        /// Sends a phone number confirmation code to the provided phone number.
        /// </summary>
        /// <param name="dto">The phone number confirmation DTO containing the phone number.</param>
        /// <returns>
        /// A response indicating the result of the operation:
        /// - 200 OK: The confirmation code was sent successfully.
        /// - 400 Bad Request: The request was invalid, or there was an error sending the confirmation code.
        /// </returns>
        [Authorize]
        [HttpPost("SendPhoneNumberConfirmationCode")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SendPhoneNumberConfirmationCode([FromBody] PhoneNumbersConfirmationDto dto)
        {
            var result = await _authService.SendPhoneNumberConfirmationCode(dto);
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Verifies the provided phone number using the confirmation code.
        /// </summary>
        /// <param name="dto">The phone number verification data transfer object containing the phone number and the confirmation code to verify.</param>
        /// <returns>
        /// A response indicating the result of the verification:
        /// - 200 OK: The phone number was verified successfully.
        /// - 400 Bad Request: The request was invalid, or the verification code was incorrect.
        /// </returns>
        [Authorize]
        [HttpPost("VerifyPhoneNumber")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VerifyPhoneNumber([FromBody] VerifyPhoneNumbersDto dto)
        {
            var result = await _authService.VerifyPhoneNumber(dto);
            if (result.IsT0)
            {
                return Ok(result.AsT0);
            }
            return BadRequest(result.AsT1);
        }

        /// <summary>
        /// Retrieves the notifications for the system administrator.
        /// </summary>
        /// <remarks>
        /// This endpoint returns a list of notifications associated with the specified administrator ID.
        /// It is accessible only to users with the "SystemAdministrator" role.
        /// </remarks>
        /// <param name="adminId">The unique identifier of the system administrator whose notifications are to be retrieved.</param>
        /// <returns>
        /// A response with status code 200 (OK) if the notifications are retrieved successfully.
        /// If the request is invalid, a status code 400 (BadRequest) is returned.
        /// If the user is unauthorized, a status code 401 (Unauthorized) is returned.
        /// </returns>

        [HttpGet("GetSystemAdminNotifications"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetSystemAdminNotifications()
        {
            var result = await _userNotificationsService
                .GetUserNotification(true);
            return result.IsT0 ?
                    Ok(result.AsT0) :
                    result.AsT1.Status == ResponseMessages.Error
                    ? BadRequest(result.AsT1)
                    : Forbid();
        }

        /// <summary>
        /// Updates the system administrator's notifications based on the provided data transfer object (DTO).
        /// </summary>
        /// <param name="dto">The data transfer object containing the notifications to be updated for the system administrator.</param>
        /// <returns>
        /// An asynchronous operation that returns an <see cref="IActionResult"/> indicating the result of the update operation.
        /// </returns>
        /// <response code="200">Returns OK if the update operation is successful.</response>
        /// <response code="400">Returns BadRequest if the update operation fails or if the input is invalid.</response>
        /// <response code="401">Returns Unauthorized if the user is not authenticated or does not have the required role.</response>
        [HttpPut("UpdateSystemAdminNotifications"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateSystemAdminNotifications(UserNotificationsForUpdateDto dto)
        {
            var result = await _userNotificationsService
                .UpdateUserNotification(dto);
            return result.Status == ResponseMessages.Error
                    ? BadRequest(result)
                    : Ok(result);
        }

        /// <summary>
        /// Retrieves or generates a registration code for the system administrator.
        /// </summary>
        /// <returns>
        /// An asynchronous operation that returns an <see cref="IActionResult"/> containing the registration code if successful.
        /// </returns>
        /// <remarks>
        /// This endpoint checks the environment and generates a registration code for administrative purposes.
        /// It is accessible only to users with the "SystemAdministrator" role.
        /// </remarks>
        /// <response code="200">Returns OK with the registration code if the operation is successful.</response>
        /// <response code="400">Returns BadRequest if the registration code cannot be generated.</response>
        /// <response code="401">Returns Unauthorized if the user is not authenticated or does not have the required role.</response>
        /// <response code="403">Returns Forbidden if the user does not have sufficient permissions.</response>
        /// <response code="404">Returns NotFound if the environment check fails.</response>
        [HttpGet("GetRegistrationCode"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetRegisterationCode()
        {
            //check environment
            var isEnvProd = _genericService.CheckEnvironment();
            if (isEnvProd)
                return NotFound(await _genericService.CreateResponse(ResponseMessages.Error, "Not valid in poduction"));
            var result = await _authService.GetOrGenerateRegistrationCode();
            return result is null ?
                BadRequest(await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ExpiredVerificationCode))
                : Ok(result);
        }

        /// <summary>
        /// Regenerates a registration code for the system administrator.
        /// </summary>
        /// <returns>
        /// An asynchronous operation that returns an <see cref="IActionResult"/> containing the registration code if successful.
        /// </returns>
        /// <remarks>
        /// This endpoint checks the environment and Regenerates a registration code for administrative purposes.
        /// It is accessible only to users with the "SystemAdministrator" role.
        /// </remarks>
        /// <response code="200">Returns OK with the registration code if the operation is successful.</response>
        /// <response code="400">Returns BadRequest if the registration code cannot be generated.</response>
        /// <response code="401">Returns Unauthorized if the user is not authenticated or does not have the required role.</response>
        /// <response code="403">Returns Forbidden if the user does not have sufficient permissions.</response>
        /// <response code="404">Returns NotFound if the environment check fails.</response>
        [HttpGet("RegenerateRegistrationCode"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> RegenerateRegistrationCode()
        {
            //check environment
            var isEnvProd = _genericService.CheckEnvironment();
            if (isEnvProd)
                return NotFound(await _genericService.CreateResponse(ResponseMessages.Error, "Not valid in poduction"));
            var result = await _authService.RegenerateRegisterCode();
            return result is null ? BadRequest(await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ExpiredVerificationCode)) : Ok(result);
        }

        private IActionResult HandleResult(OneOf<AuthResponse, Response> result, UserJourneyForReadDto? userJourney)
        {
            if (result.IsT1)
                return result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result.AsT1);
            var authResponse = result.AsT0;

            authResponse.UserJourney = userJourney;
            return authResponse.Status == ResponseMessages.Error ? BadRequest(authResponse) : Ok(authResponse);
        }

        private async Task AuditLogForConfirmEmail(ApplicationUser user)
        {
            var auditLog = await _dbContext.AuditLogs
                .Where(a => a.Changes
                .Contains(user.ConcurrencyStamp))
                .FirstOrDefaultAsync();
            if (auditLog is not null)
            {
                auditLog.UserId = user.Id;
                auditLog.Username = new NamingFormatter()
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    NamingFormatterType = "FL"
                }.ToString();
                auditLog.Action = "Confirm Email";
                _dbContext.Update(auditLog);
                await _dbContext.SaveChangesAsync();
            }
        }

        private async Task<IActionResult> HandleConfirmEmailResult(IdentityResult result, ApplicationUser user, bool isRedirect)
        {
            var status = result.Succeeded ? ResponseMessages.ThankYouForConfirmingYourEmail
                : ResponseMessages.YourEmailIsNotConfirmed;
            await AuditLogForConfirmEmail(user);
            var userInEntity = await _entityUserUnitOfWork.ReadRecordByExpressionAsync(eu => eu.ApplicationUserId == user.Id);
            var userInJoinRequest = await _joiningRequestsUnitOfWork.ReadRecordByExpressionAsync(jr => jr.ApplicationUserId == user.Id);
            if (userInEntity is not null || userInJoinRequest is not null)
                return isRedirect ? Redirect($"{Routes.LoginPage(_webHostEnvironment)}") : Ok("/login");
            else
            {
                var jwToken = await _authService.GenerateJwtToken(_authService.CreateTokenClaims, user, Guid.Empty, false, true, null, false);
                var userData = new StringBuilder();
                userData.AppendLine($"UserId:'{user.Id}' Email:'{user.Email}' FirstName:'{user.FirstName}' LastName:'{user.LastName}' " +
                    $"JwToken:'{jwToken.Token}' AccessTokenExpiresAt:'{jwToken.AccessTokenExpiresAt}' RefreshToken:'{jwToken.RefreshToken}' RefreshTokenExpiresAt:'{jwToken.RefreshTokenExpiresAt}' ");
                var cookieOptions = new CookieOptions
                {
                    // true for production
                    HttpOnly = false,
                    Expires = DateTime.UtcNow.AddHours(1),
                    Secure = true,
                    IsEssential = true,
                };
                _httpContextAccessor.HttpContext.Response.Cookies.Append("userData", userData.ToString(), cookieOptions);
                return isRedirect ? Redirect($"{Routes.VerifySuccessPage(_webHostEnvironment)}?UI={user.Id}") : Ok($"verifySuccess?UI={user.Id}");
            }
        }
    }
}