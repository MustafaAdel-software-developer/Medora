namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Produces("application/json")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IEntityUserService _entityUserService;
        private readonly IEmailService _emailService;
        private readonly ITwilioSmsService _twilioSmsService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly TwilioSettings _settings;
        private readonly IUserNotificationsService _userNotificationsService;
        private readonly ILogger<UsersController> _logger;
        private readonly INotificationAuditLogUnitOfWork _notificationAuditLogUnitOfWork;

        public UsersController(IUserService userService, IEmailService emailService,
            IEntityUserService entityUserService,
            ITwilioSmsService twilioSmsService,
            IHttpClientFactory httpClientFactory,
            IOptions<TwilioSettings> settings,
            IUserNotificationsService userNotificationsService, ILogger<UsersController> logger, INotificationAuditLogUnitOfWork notificationAuditLogUnitOfWork)
        {
            _userService = userService;
            _emailService = emailService;
            _entityUserService = entityUserService;
            _twilioSmsService = twilioSmsService;
            _httpClientFactory = httpClientFactory;
            _settings = settings.Value;
            _userNotificationsService = userNotificationsService;
            _logger = logger;
            _notificationAuditLogUnitOfWork = notificationAuditLogUnitOfWork;
        }

        /// <summary>
        /// Retrieves a list of all users from the system.
        /// </summary>
        /// <returns>
        /// Returns an HTTP 200 OK response containing a list of user information if the operation is successful.
        /// </returns>

        [NonAction]
        [HttpGet("GetAllUsers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllUsers()
        {
            return Ok(await _userService.GetAllUsers());
        }

        /// <summary>
        /// Retrieves a user's information by their unique identifier.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <returns>
        /// If the user is found, returns an HTTP 200 OK response with the user's information.
        /// If the user is not found or an error occurs, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpGet("GetUserById/{userId}"), AuthorizeUserData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserById(string userId)
        {
            var result = await _userService.GetUserById(userId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Edits a user's information based on their unique identifier and the provided data.
        /// </summary>
        /// <param name="userId">The unique identifier of the user to be edited.</param>
        /// <param name="dto">The data containing the updated user information.</param>
        /// <returns>
        /// If the user information is successfully updated, returns an HTTP 200 OK response with the updated user data.
        /// If the update operation fails, returns an HTTP 200 OK response with an email confirmation request (if applicable).
        /// </returns>
        [HttpPut("EditUser/{userId}"), AuthorizeUserData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Edit(string userId, [FromForm] UserSettingsForUpdateDto dto)
        {
            var result = await _userService.Edit(userId, dto);
            if (result.IsT0)
            {
                var userResult = result.AsT0;
                if (userResult.IsNewEmail)
                {
                    var authResult = new AuthResponse();
                    authResult.Email = userResult.Email;
                    authResult.UserId = userResult.Id.ToString();
                    var emailResult = await _emailService.SendEmailConfirmation(authResult);
                    if (emailResult.IsT1)
                        return BadRequest(emailResult.AsT1);
                    return Ok(emailResult.AsT0);
                }

                return Ok(result.AsT0);
            }

            return BadRequest(result.AsT1);
        }

        /// <summary>
        /// update user privacy base on their id.
        /// </summary>
        /// <param name="userId">The unique identifier of the user to be updated.</param>
        /// <param name="privacyForUpdateDto">The data containing the updated user privacy information.</param>
        /// <returns>
        /// If the user account is successfully updated, returns an HTTP 200 OK response.
        /// </returns>
        [HttpPut("EditUserPrivacy/{userId}"), AuthorizeUserData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> EditUserPrivacy(string userId,
            [FromBody] UserPrivacyForUpdateDto privacyForUpdateDto)
        {
            var result = await _userService.EditUserPrivacy(userId, privacyForUpdateDto);
            if (result.IsT0)
            {
                return Ok(result.AsT0);
            }

            return BadRequest(result.AsT1);
        }

        /// <summary>
        /// get the user privacy their unique identifier.
        /// </summary>
        /// <param name="userId">The unique identifier of the user to be deleted.</param>
        /// <returns>
        /// If the user privacy is retrieved successfully , returns an HTTP 200 OK response.
        /// </returns>

        [HttpGet("GetUserPrivacy/{userId}"), AuthorizeUserData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetUserPrivacy(string userId)
        {
            var result = await _userService.GetUserPrivacy(userId);
            if (result.IsT0)
            {
                return Ok(result.AsT0);
            }
            return BadRequest(result.AsT1);
        }

        /// <summary>
        /// Deletes a user account based on their unique identifier.
        /// </summary>
        /// <param name="userId">The unique identifier of the user to be deleted.</param>
        /// <returns>
        /// If the user account is successfully deleted, returns an HTTP 200 OK response.
        /// </returns>
        [HttpDelete("DeleteSystemAdmin/{userId}"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(string userId)
        {
            var result = await _userService.DeleteSystemAdmin(userId);
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Enables or disables a system administrator account based on the provided user ID and update information.
        /// </summary>
        /// <param name="userId">The ID of the user to be enabled or disabled as a system administrator.</param>
        /// <param name="dto">The data transfer object containing the information required to update the admin user status.</param>
        /// <returns>
        /// An IActionResult indicating the result of the operation.
        /// - Returns 200 OK if the operation is successful.
        /// - Returns 400 Bad Request if the operation fails.
        /// </returns>
        /// <response code="200">Indicates that the system administrator account was successfully enabled or disabled.</response>
        /// <response code="400">Indicates that there was an error in the request or the operation could not be completed.</response>
        [HttpPut("EnableOrDisableSystemAdmin/{userId}"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> EnableOrDisableSystemAdmin(string userId, AdminUsersForUpdateDto dto)
        {
            var result = await _userService.EnableOrDisableSystemAdmin(userId, dto);
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Retrieves a user's entities names by his unique identifier.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <returns>
        /// If the user is found, returns an HTTP 200 OK response with the user's entities names and ids.
        /// If the user is not found or an error occurs, returns an HTTP 404 Not Found with an error message.
        /// </returns>

        [HttpGet("GetUserEntitiesById/{userId}"), AuthorizeUserData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserEntitiesById(string userId)
        {
            var result = await _entityUserService.GetUserEntitiesById(userId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// a webhook endpoint for receiving the sms messages status.
        /// </summary>
        /// <param name="status">the message status</param>
        /// <param name="to">the message receiver phone number</param>
        /// <returns>
        /// If the number is found, returns an HTTP 200 OK response
        /// If the number is not found , returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("SmsStatus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CheckSmsDeliveryStatus([FromForm] string messageStatus, [FromForm] string messageSid)
        {
            var response = await _userService.HandleSmsDeliveryCallbackAsync(messageSid, messageStatus);

            return response.Status switch
            {
                ResponseMessages.Success => Ok(),
                ResponseMessages.MsgNotFound => NotFound(),
                _ => BadRequest()
            };
        }

        /// <summary>
        /// a webhook endpoint for receiving the opt-in opt-out sms messages.
        /// </summary>
        /// <param name="body">the message body</param>
        /// <param name="from">the message sender phone number</param>
        /// <returns>
        /// If the number is found, returns an HTTP 200 OK response
        /// If the number is not found , returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("TwilioWebHook")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> EnableDisableUserSmsNotification([FromForm] string body, [FromForm] string from)
        {
            body = body.ToLower();
            var currentRoute = $"{HttpContext.Request.Host}{HttpContext.Request.Path}".ToLower();

            if ((body.Contains("testdev") && !currentRoute.Contains("testdev")) ||
                (body.Contains("staging") && !currentRoute.Contains("staging")))
            {
                return await PostToTestDevOrStaging(body, from);
            }

            var result = await _twilioSmsService.OptInOptOutTask(from, body);

            if (result.IsT1)
            {
                // Return the XML response
                return Content(result.AsT1.ToString(), "application/xml");
            }
            else
            {
                // Handle the response in case it's not a Twilio message
                return NotFound(result.AsT0);
            }
        }

        /// <summary>
        /// Posts a message to either the staging or test/dev Twilio webhook based on the message body.
        /// </summary>
        /// <param name="body">The message body</param>
        /// <param name="from">The sender's identifier</param>
        /// <returns>
        /// If successful, returns an HTTP 200 OK response with the webhook's response
        /// If an error occurs, returns an HTTP 400 bad request with an error message
        /// </returns>
        /// <remarks>
        /// This method determines the webhook URL based on whether the body contains "staging".
        /// It uses form-encoded content to send the body and from parameters.
        /// </remarks>
        private async Task<IActionResult> PostToTestDevOrStaging(string body, string from)
        {
            var client = _httpClientFactory.CreateClient();
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("body", body),
                new KeyValuePair<string, string>("from", from)
            });

            string url = body.Contains("staging")
                ? _settings.StagingTwilioWebhook
                : _settings.TestDevTwilioWebhook;

            try
            {
                var response = await client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                var responseBody = await response.Content.ReadAsStringAsync();
                return Ok(responseBody);
            }
            catch (Exception e)
            {
                // Log the exception
                return StatusCode(StatusCodes.Status400BadRequest,
                    $"Error posting to {url}: {e.Message}");
            }
        }

        /// <summary>
        /// An API endpoint for creating a user pin code.
        /// </summary>
        /// <param name="userPinCodeForCreateDto">The user pin code data transfer object</param>
        /// <returns>
        /// If successful, returns an HTTP 200 OK response
        /// If unauthorized, returns an HTTP 401 Unauthorized response
        /// For other failures, returns an HTTP 400 Bad Request response
        /// </returns>
        [HttpPut("SetUserPinCode")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> SetUserPinCode([FromBody] UserPinCodeForCreateDto userPinCodeForCreateDto)
        {
            var result = await _userService.SetUserPinCode(userPinCodeForCreateDto);
            if (result.IsT0)
            {
                if (result.AsT0.Status == ResponseMessages.UnAuthorized)
                    return Unauthorized();
                if (result.AsT0.Status == ResponseMessages.Error)
                    return BadRequest(result.AsT0);
            }
            return Ok(result.AsT1);
        }

        /// <summary>
        /// An API endpoint for sending a contact form submission to administrators.
        /// </summary>
        /// <param name="mailFromLandingPageDto">The contact form data transfer object</param>
        /// <returns>
        /// If successful, returns an HTTP 200 OK response
        /// If unsuccessful, returns an HTTP 400 Bad Request response
        /// </returns>
        /// <remarks>
        /// This endpoint is accessible anonymously.
        /// </remarks>
        [HttpPost("SendContactForm")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AllowAnonymous]
        public async Task<IActionResult> SendContactForm([FromBody] SendMailFromLandingPageDto mailFromLandingPageDto)
        {
            var result = await _emailService.SendMailToAdmins(mailFromLandingPageDto);
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Retrieves a list of all admin users.
        /// </summary>
        /// <remarks>
        /// This endpoint is accessible only to users with the "SystemAdministrator" role.
        /// It returns a list of all admin users in the system.
        /// </remarks>
        /// <returns>
        /// A response with status code 200 (OK) containing a list of admin users.
        /// </returns>
        /// <response code="200">Returns the list of all admin users.</response>
        [HttpGet("GetAllAdmins"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAdmins()
        {
            return Ok(await _userService.GetAllAdmins());
        }

        /// <summary>
        /// Change twilio status enable or disable.
        /// </summary>
        /// <remarks>
        /// This endpoint is accessible only to users with the "SystemAdministrator" role.
        /// It returns status of 200 if success change or 400 in failure.
        /// </remarks>
        /// <returns>
        /// A response with status code 200 (OK) when status is changed.
        /// A response with status code 400 (BadRequest) when status is not changed.
        /// </returns>
        [HttpPost("ChangeTwilioStatus"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ChangeTwilioStatus(TwilioStatus changeStatus)
        {
            var result = await _twilioSmsService.ChangeTwilioServiceStatus(changeStatus);
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Check twilio status enable or disable.
        /// </summary>
        /// <remarks>
        /// This endpoint is accessible only to users
        /// </remarks>
        /// <returns>
        /// A response with status code 200 (OK).
        /// </returns>
        [HttpGet("CheckTwilioStatus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CheckTwilioStatus()
        {
            return Ok(await _twilioSmsService.CheckTwilioServiceStatus());
        }

        /// <summary>
        /// Retrieves the notifications for a specific user.
        /// </summary>
        /// <remarks>
        /// This endpoint returns a list of notifications associated with the specified user ID.
        /// It is accessible only to authenticated users.
        /// </remarks>
        /// <param name="userId">The unique identifier of the user whose notifications are to be retrieved.</param>
        /// <returns>
        /// A response with status code 200 (OK) if the notifications are retrieved successfully.
        /// If the request is invalid, a status code 400 (BadRequest) is returned.
        /// If the user is unauthorized, a status code 401 (Unauthorized) is returned.
        /// </returns>
        [HttpGet("GetUserNotifications")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetUserNotifications()
        {
            var result = await _userNotificationsService
                .GetUserNotification(false);
            return result.IsT0
                    ? Ok(result.AsT0)
                    : result.AsT1.Status == ResponseMessages.Error
                    ? BadRequest(result.AsT1)
                    : Forbid();
        }

        /// <summary>
        /// Updates the user notifications based on the provided data transfer object (DTO).
        /// </summary>
        /// <param name="dto">The data transfer object containing the user notifications to be updated.</param>
        /// <returns>
        /// An asynchronous operation that returns an <see cref="IActionResult"/> indicating the result of the update operation.
        /// </returns>
        /// <response code="200">Returns OK if the update operation is successful.</response>
        /// <response code="400">Returns BadRequest if the update operation fails or if the input is invalid.</response>
        /// <response code="401">Returns Unauthorized if the user is not authenticated.</response>
        [HttpPut("UpdateUserNotifications")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateUserNotifications(UserNotificationsForUpdateDto dto)
        {
            var result = await _userNotificationsService
                .UpdateUserNotification(dto);
            return result.Status == ResponseMessages.Error
                    ? BadRequest(result)
                    : Ok(result);
        }

        /// <summary>
        /// Sends a test SMS notification to the current user.
        /// </summary>
        /// <remarks>
        /// This endpoint triggers a test SMS notification for the currently authenticated user.
        /// </remarks>
        /// <returns>
        /// An asynchronous operation that returns an <see cref="IActionResult"/> indicating the result of the operation.
        /// </returns>
        /// <response code="200">Returns OK if the SMS was successfully sent.</response>
        /// <response code="400">Returns BadRequest if there was an error sending the SMS.</response>
        /// <response code="403">Returns Forbidden if the user is not authorized to perform this action.</response>
        [HttpPost("TestUserSMSNotification")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> TestUserSMSNotification()
        {
            var result = await _userService.TestUserSMSNotification();
            return result.Status switch
            {
                ResponseMessages.Success => Ok(result),
                ResponseMessages.UnAuthorized => Forbid(),
                _ => BadRequest(result)
            };
        }

        /// <summary>
        /// Sends a test email notification to the current user.
        /// </summary>
        /// <remarks>
        /// This endpoint triggers a test email notification for the currently authenticated user.
        /// </remarks>
        /// <returns>
        /// An asynchronous operation that returns an <see cref="IActionResult"/> indicating the result of the operation.
        /// </returns>
        /// <response code="200">Returns OK if the email was successfully sent.</response>
        /// <response code="400">Returns BadRequest if there was an error sending the email.</response>
        /// <response code="403">Returns Forbidden if the user is not authorized to perform this action.</response>
        [HttpPost("TestUserEmailNotification")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> TestUserEmailNotification()
        {
            var result = await _userService.TestUserEmailNotification();
            return result.Status switch
            {
                ResponseMessages.Success => Ok(result),
                ResponseMessages.UnAuthorized => Forbid(),
                _ => BadRequest(result)
            };
        }
    }
}