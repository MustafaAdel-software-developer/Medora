namespace MedExchange.Common.Concretes.Services.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly EmailConfiguration _emailConfig;
        private readonly IUrlHelper _urlHelper;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IGenericService _genericService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDataProtectorService _dataProtectionService;
        private readonly ILogger<EmailService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IBaseUnitOfWork<GlobalInfo> _globalInfoUnitOfWork;
        private readonly IServiceProvider _serviceProvider;

        public EmailService(EmailConfiguration emailConfig, UserManager<ApplicationUser> userManager, IUrlHelper urlHelper, IHttpContextAccessor contextAccessor,
            IGenericService genericService, IWebHostEnvironment webHostEnvironment, IDataProtectorService dataProtectionService, ILogger<EmailService> logger, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IBaseUnitOfWork<GlobalInfo> globalInfoUnitOfWork,
            IServiceProvider serviceProvider)
        {
            _emailConfig = emailConfig;
            _userManager = userManager;
            _urlHelper = urlHelper;
            _contextAccessor = contextAccessor;
            _genericService = genericService;
            _webHostEnvironment = webHostEnvironment;
            _dataProtectionService = dataProtectionService;
            _logger = logger;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _globalInfoUnitOfWork = globalInfoUnitOfWork;
            _serviceProvider = serviceProvider;
        }

        public async Task<Response> InviteStaff(List<string> staffEmail, InvitationsData dto, string entityName)
        {
            var globalInfo = await _genericService.GetGlobalInfo();
            var MedExchangeCorporateAddress = globalInfo.MedExchangeCorporateAddress.ToString();

            var emailData = !bool.Parse(dto.IsProvider) ? new EmailData { EmailBody = ResponseMessages.ViewInvitationMessage } : new EmailData { EmailBody = ResponseMessages.ViewProviderInvitationMessage };
            var body = emailData.EmailBody;
            var emailResult = false;
            foreach (var email in staffEmail)
            {
                var userExists = await _userManager.FindByEmailAsync(email) != null;

                var callBackUrl = GetViewInvitationLink(dto, email);
                var formattedEmailBody = string.Format(body, entityName, callBackUrl.Result, MedExchangeCorporateAddress);
                var message = new EmailSender(new string[] { email! }, ResponseMessages.InvitationLink, formattedEmailBody, nameof(ResponseMessages.ViewInvitationMessage));
                emailResult = await SendEmail(message, userExists ? ToType.User : ToType.ExternalUser);
            }

            if (emailResult)
                return new Response { Status = ResponseMessages.Success, Message = ResponseMessages.InvitationSent };
            return new Response { Status = ResponseMessages.Error, Message = ResponseMessages.InvalidSendingEmail };
        }

        public async Task<Response> InviteSystemAdmin(string systemAdminEmail, Guid invitationId)
        {
            var globalInfo = await _genericService.GetGlobalInfo();
            var MedExchangeCorporateAddress = globalInfo.MedExchangeCorporateAddress.ToString();

            var userExists = await _userManager.FindByEmailAsync(systemAdminEmail) != null;

            var emailData = new EmailData { EmailBody = ResponseMessages.ViewSystemAdminInvitationMessage };
            var body = emailData.EmailBody;

            var callBackUrl = await GetSystemAdminInvitationLink(invitationId);
            var formattedEmailBody = string.Format(body, callBackUrl, MedExchangeCorporateAddress);
            var message = new EmailSender(new string[] { systemAdminEmail! }, ResponseMessages.InvitationLink, formattedEmailBody, nameof(ResponseMessages.ViewSystemAdminInvitationMessage));
            var emailResult = await SendEmail(message, userExists ? ToType.User : ToType.ExternalUser);

            if (emailResult)
                return new Response { Status = ResponseMessages.Success, Message = ResponseMessages.InvitationSent };
            return new Response { Status = ResponseMessages.Error, Message = ResponseMessages.InvalidSendingEmail };
        }

        private async Task<string> GetSystemAdminInvitationLink(Guid InvitaionId)
        {
            var context = _contextAccessor.HttpContext;
            var scheme = context.Request.Scheme + "://" + context.Request.Host;
            var callBackUrl = scheme +
            _urlHelper.Action(Actions.RedirectViewInvitation, ApiControllers.Invitations, new { invitationId = InvitaionId });
            return callBackUrl;
        }

        private async Task<string> GetViewInvitationLink(InvitationsData dto, string email)
        {
            var formattedDate = DateTime.Parse(dto.InvitationDate).ToString("yyyy-MM-dd'T'HH:mm:ss");
            return bool.Parse(dto.IsProvider) ?
                             $"{Routes.ViewInvitation(_webHostEnvironment)}?EId={_dataProtectionService.ProtectData(dto.EntityId.ToString())}&EN={dto.EntityName}&IP={_dataProtectionService.ProtectData(dto.IsProvider.ToString())}&SR={_dataProtectionService.ProtectData(dto.StaffRole.ToString())}&InvID={_dataProtectionService.ProtectData(dto.Id.ToString())}&E={email}&IDate={_dataProtectionService.ProtectData(formattedDate)}"
                             :
                             $"{Routes.ViewInvitation(_webHostEnvironment)}?EId={_dataProtectionService.ProtectData(dto.EntityId.ToString())}&EN={dto.EntityName}&SR={_dataProtectionService.ProtectData(dto.StaffRole.ToString())}&InvID={_dataProtectionService.ProtectData(dto.Id.ToString())}&E={email}&IDate={_dataProtectionService.ProtectData(formattedDate)}";
        }

        private async Task<AuthResponse> EmailResult(EmailData emailData)
        {
            var formattedEmailBody = await SetEmailBodyFormat(emailData, emailData.VerificationCode);
            var message = new EmailSender(new string[] { emailData.Email! }, ResponseMessages.ConfirmYourEmail, formattedEmailBody!, nameof(ResponseMessages.ConfirmYourEmail));
            var emailResult = await SendEmail(message, ToType.User);

            var user = await _userManager.FindByIdAsync(emailData.UserId);
            if (emailResult)
                return new AuthResponse
                {
                    Status = ResponseMessages.PendingConfirmEmail,
                    Message = ResponseMessages.PleaseVerifyYourEmail,
                    UserId = emailData.UserId,
                    FirstName = user.FirstName,
                    MiddleName = user.MiddleName,
                    LastName = user.LastName,
                    Email = user.Email,
                };
            return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.InvalidSendingEmail };
        }

        private async Task<string> GetEmailConfirmationToken(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return await _userManager.GenerateEmailConfirmationTokenAsync(user);
        }

        public async Task<bool> SendEmail(EmailSender message, ToType toType = ToType.User)
        {
            try
            {
                // Add subject prefix
                var subjectPrefix = GetSubjectPrefix();
                message.Subject = $"{subjectPrefix}{message.Subject}";

                // Retrieve customer support information
                var customerSupport =await _globalInfoUnitOfWork.ReadAsync();

                // Replace customerSupportURL placeholder if support info exists
                if (customerSupport?.Any() == true)
                {
                    var customerSupportUrl = customerSupport.First().SupportUrl;
                    message.Content = message.Content.Replace("customerSupportURL", customerSupportUrl);
                }

                // Create and send email
                var emailMessage = CreateEmailMessage(message);
                await SendAsync(emailMessage);
                
                await logNotification(emailMessage, toType);
                
                return true;
            }
            catch (Exception ex)
            {
                // Log the exception
                _logger.LogError(ex, "Failed to send email");

                await logNotification(message, toType);
            }

            return false;
        }

        private async Task<bool> logNotification(OneOf<MimeMessage, EmailSender> message, ToType toType)
        {
            try
            {
                var balAssembly = Assembly.Load("MedExchange.BAL");
                var recipientType = balAssembly.GetType("MedExchange.BAL.Domains.NotificationsAuditLog.Dtos.NotificationAuditLogRecipientEmailOrPhoneNumberDto");


                // Build the strongly-typed List<T>
                var listType = typeof(List<>).MakeGenericType(recipientType);
                var listInstance = Activator.CreateInstance(listType);

                var emailAddresses = message.IsT0
                    ? message.AsT0.To.OfType<MailboxAddress>().Select(addr => addr.Address)
                    : message.AsT1.To.Select(addr => addr.Address);

                // Add all recipient emails to the list
                foreach (var email in emailAddresses) // emailList is List<string> or your source list of emails
                {
                    var recipientInstance = Activator.CreateInstance(recipientType);
                    recipientType.GetProperty("EmailOrPhoneNumber")?.SetValue(recipientInstance, email);
                    listType.GetMethod("Add")?.Invoke(listInstance, new[] { recipientInstance });
                }

                var notificationAuditLogDto = new
                {
                    FromName = _emailConfig.Name ?? ResponseMessages.System,
                    FromEmailOrPhoneNumber = message.IsT0 ? message.AsT0.From.ToString() : message.AsT1.From.ToString(),
                    ToType = toType,
                    NotificationsType = NotificationsTypes.Email,
                    Status = message.IsT0 ? TransmissionStatus.Sent : TransmissionStatus.Failed,
                    MessageTitle = message.IsT0 ? message.AsT0.Subject.ToString() : message.AsT1.Subject.ToString(),
                    MessageContents = message.IsT0 ? message.AsT0.HtmlBody.ToString() : message.AsT1.Content.ToString(),
                    TransmissionError = message.IsT0 ? null : ResponseMessages.FailedToSendEmail,
                    ToEmailsOrPhoneNumber = listInstance
                };

                var dtoType = balAssembly.GetType("MedExchange.BAL.Domains.NotificationsAuditLog.Dtos.NotificationAuditLogForCreateDto");

                var notificationAuditLogInstance = Activator.CreateInstance(dtoType);

                foreach (var prop in notificationAuditLogDto.GetType().GetProperties())
                {
                    var targetProp = dtoType.GetProperty(prop.Name);
                    if (targetProp != null && targetProp.CanWrite)
                    {
                        var value = prop.GetValue(notificationAuditLogDto);
                        targetProp.SetValue(notificationAuditLogInstance, value);
                    }
                }

                var uowConcreteType = balAssembly.GetType("MedExchange.BAL.Domains.NotificationsAuditLog.Contracts.UnitOfWorks.INotificationAuditLogUnitOfWork");

                if (uowConcreteType == null)
                    return false
                        ;
                var notificationAuditLogUOW = _serviceProvider.GetService(uowConcreteType);

                var logMethod = uowConcreteType.GetMethod("LogNotificationAsync");

                var task = (Task)logMethod.Invoke(notificationAuditLogUOW, new object[] { notificationAuditLogInstance });
                await task;
            }
            catch (TargetInvocationException tie) when (tie.InnerException != null)
            {
                _logger.LogError(tie.InnerException, "Failed to log email notification (invocation error)");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to log email notification");
            }

            return true;
        }

        private string GetSubjectPrefix()
        {
            if (_httpContextAccessor.HttpContext is not null)
            {
                var request = _httpContextAccessor.HttpContext.Request;
                var requestHost = request.Host.Host;

                if (requestHost.Contains("testdev.servicenow.com"))
                {
                    return "[test] ";
                }
                else if (requestHost.Contains("staging.servicenow.com"))
                {
                    return "[staging] ";
                }
            }
            return string.Empty;
        }

        public async Task<OneOf<AuthResponse, Response>> SendEmailConfirmation(AuthResponse result)
        {
            var userResult = await _userManager
                .Users
                .Where(u => u.Email == result.Email && !u.IsAdmin)
                .FirstOrDefaultAsync();
            if (userResult is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserNotFound);

            if (userResult.Id != null && !userResult.EmailConfirmed)
            {
                var emailConfirmationToken = await GetEmailConfirmationToken(userResult.Id);
                var code = _genericService.GenerateVerificationCode(6);
                userResult.VerificationCode = code;
                userResult.VerificationCodeCreatedAt = DateTime.UtcNow;
                userResult.Email = result.Email;
                await _userManager.UpdateAsync(userResult);
                var emailData = new EmailData()
                {
                    EmailBody = ResponseMessages.PleaseConfirmYourEmailAddressClickHere,
                    UserId = userResult.Id,
                    Token = emailConfirmationToken,
                    Email = result.Email,
                    VerificationCode = userResult.VerificationCode
                };
                var emailResult = await EmailResult(emailData);
                if (emailResult != null)
                    return emailResult;
                return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.InvalidSendingEmail };
            }
            return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.EmailAlreadyConfirmed };
        }

        private async Task<string> SetEmailBodyFormat(EmailData emailData, string code)
        {
            var globalInfo = await _genericService.GetGlobalInfo();
            var customerSupportUrl = globalInfo.SupportUrl;
            var MedExchangeCorporateAddress = globalInfo.MedExchangeCorporateAddress.ToString();

            var body = emailData.EmailBody;
            if (body.Contains("{customerSupportURL}"))
            {
                
                body = body.Replace("{customerSupportURL}", customerSupportUrl);
            }
            return string.Format(body, code, MedExchangeCorporateAddress);
        }

        private MimeMessage CreateEmailMessage(EmailSender message)
        {
            foreach (var kvp in ResponseMessages.Type.Where(kvp => message.NameOfVariable == (kvp.Key)))
            {
                message.From = SetTypeEmailSender(kvp.Value).Result;
                break;
            }
            var emailMessage = new MimeMessage();

            var fromName = string.IsNullOrEmpty(message.Name) ? _emailConfig.Name : message.Name;
            var fromAddress = string.IsNullOrEmpty(message.From) ? _emailConfig.From : message.From;
            emailMessage.From.Add(new MailboxAddress(fromName, fromAddress));
            emailMessage.To.AddRange(message.To);
            emailMessage.Subject = message.Subject;

            message.From = fromAddress;
            message.Name = fromName;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = message.Content,
                TextBody = "Please view this email in HTML format."
            };

            if (message.Attachments != null)
            {
                foreach (var attachment in message.Attachments)
                {
                    var fullPath = Path.Combine(Directory.GetCurrentDirectory(), attachment.FilePath);
                    var normalizedFilePath = fullPath.Replace("\\", "/").Replace("//", "/");

                    if (File.Exists(normalizedFilePath))
                        bodyBuilder.Attachments.Add(attachment.FileName, File.ReadAllBytes(normalizedFilePath), ContentType.Parse(attachment.ContentType));
                }
            }

            emailMessage.Body = bodyBuilder.ToMessageBody();
            _logger.LogInformation("RAW MIME MESSAGE:\n" + emailMessage.ToString());

            return emailMessage;
        }

        private async Task SendAsync(MimeMessage mailMessage)
        {
            using var client = new SmtpClient();
            try
            {
                client.ServerCertificateValidationCallback = ServerCertificateValidationCallback;

                if (_emailConfig.SecureConnection)
                    await client.ConnectAsync(_emailConfig.SmtpServer, _emailConfig.Port, true);
                else
                    await client.ConnectAsync(_emailConfig.SmtpServer, _emailConfig.Port, MailKit.Security.SecureSocketOptions.None);

                client.AuthenticationMechanisms.Remove("XOAUTH2");
                await client.AuthenticateAsync(_emailConfig.UserName, _emailConfig.Password);

                await client.SendAsync(mailMessage);

                _logger.LogInformation("********************* Email started here  **********************");
                _logger.LogInformation(mailMessage.HtmlBody.ToString());
                _logger.LogInformation("********************* Email ended here  **********************");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email");
                throw;
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }

        public async Task<Response> SendMailToAdmins(SendMailFromLandingPageDto mailFromLandingPageDto)
        {
            var legalInfo = await _genericService.GetGlobalInfo();

            var phoneNumberText = string.IsNullOrEmpty(mailFromLandingPageDto.PhoneNumber) ? string.Empty : "Phone Number: " + mailFromLandingPageDto.PhoneNumber;
            var messageText = string.IsNullOrEmpty(mailFromLandingPageDto.Message) ? string.Empty : "Message: " + mailFromLandingPageDto.Message;

            var formattedEmailBody = string.Format(ResponseMessages.ContactFormEmailBody, mailFromLandingPageDto.Name, mailFromLandingPageDto.Email, phoneNumberText, messageText, legalInfo.MedExchangeCorporateAddress.ToString());
            var applyUpdateSystemAdminUser = _configuration.GetSection("MigrationSettings:ApplyUpdateSystemAdminUser").Get<bool>();
            var emailRecipients = applyUpdateSystemAdminUser
                ? new[] { "abdel.elsaadi@acceleratedhcs.com", "simon.dobretsov@acceleratedhcs.com" }
                : new[] { "amr.ibrahem@nweave.com", "systemadmin@example.com" };

            // Create the EmailSender message with the selected recipients
            var message = new EmailSender(
                emailRecipients,
                ResponseMessages.ContactFormSubmission,
                formattedEmailBody,
                mailFromLandingPageDto.Email,
                mailFromLandingPageDto.Name
            );
            var emailResult = await SendEmail(message, ToType.SystemAdmin);

            if (!emailResult)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidSendingEmail);


            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.EmailSent);
        }

        public async Task<AuthResponse> SendPasswordResetAsync(string email, bool isAdmin)
        {
            var user = await _userManager
               .Users
               .Where(u => u.Email == email && u.IsAdmin == isAdmin)
               .SingleOrDefaultAsync();
            if (user is not null && user.EmailConfirmed)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var forgotPasswordLink = GetForgotPasswordLink(token, user.Email, isAdmin);
                await SendForgotPasswordEmail(user.Email, forgotPasswordLink);
                return new AuthResponse { Status = ResponseMessages.Success, Message = ResponseMessages.PasswordChangeRequest(user.Email) };
            }
            return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.InvalidSendingEmailOrEmailMustBeConfirmed };
        }

        private string GetForgotPasswordLink(string token, string email, bool isAdmin)
        {
            var context = _contextAccessor.HttpContext;
            var resetPasswordRouteValues = new { token, email, isAdmin };
            var forgotPasswordLink = _urlHelper.Action(Actions.ResetPassword, ApiControllers.Authentication, resetPasswordRouteValues);
            return $"{context.Request.Scheme}://{context.Request.Host}{forgotPasswordLink}";
        }

        private async Task SendForgotPasswordEmail(string userEmail, string forgotPasswordLink)
        {
            var emailBody = new EmailData { EmailBody = ResponseMessages.ToResetYourPassword };
            var formattedEmailBody = await SetEmailBodyFormat(emailBody, forgotPasswordLink);
            var message = new EmailSender(new string[] { userEmail }, ResponseMessages.ForgotPasswordLink, formattedEmailBody, nameof(ResponseMessages.ToResetYourPassword));
            var emailResult = await SendEmail(message, ToType.User);
        }

        // ServerCertificateValidationCallback that always returns true (accepts any certificate)
        private static bool ServerCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        public async Task<GlobalInfo> GetGlobalInfo()
        {
            var fromEmail = await _globalInfoUnitOfWork.ReadAsync();

            return fromEmail?.LastOrDefault();
        }

        private async Task<string> SetTypeEmailSender(EmailSenderTypes types)
        {
            var globalInfo = await GetGlobalInfo();
            if (globalInfo == null)
            {
                return null;
            }
            return types switch
            {
                EmailSenderTypes.General => globalInfo.SupportEmail,
                EmailSenderTypes.Legal => globalInfo.LegalEmail,
                EmailSenderTypes.Patient => globalInfo.PatientNoticeEmail,
                EmailSenderTypes.Practice => globalInfo.PracticeNoticeEmail,
                _ => globalInfo.SupportEmail
            };
        }
    }
}