namespace MedExchange.Common.Concretes.Services.TwilioService
{
    public class TwilioSmsService : ITwilioSmsService
    {
        private readonly TwilioSettings _settings;
        private readonly IGenericService _genericService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IBaseUnitOfWork<Patients> _patientsUnitOfWork;
        private readonly IBaseUnitOfWork<ConfigurationSettings> _configurationSettings;
        private readonly IWebHostEnvironment _env;
        private readonly IBaseUnitOfWork<EntityUserNotifications> _entityUserNotificationsUnitOfWork;
        private readonly IBaseUnitOfWork<UserNotifications> _userNotificationsUnitOfWork;
        private readonly IBaseUnitOfWork<Notifications> _notificationsUnitOfWork;
        private readonly ILogger<TwilioSmsService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public TwilioSmsService(IOptions<TwilioSettings> settings, IGenericService genericService,
            UserManager<ApplicationUser> userManager, IBaseUnitOfWork<ConfigurationSettings> configurationSettings, IServiceProvider serviceProvider,
            IBaseUnitOfWork<Patients> patientsUnitOfWork, IWebHostEnvironment env, IBaseUnitOfWork<EntityUserNotifications> entityUserNotificationsUnitOfWork,
            IBaseUnitOfWork<UserNotifications> userNotificationsUnitOfWork, IBaseUnitOfWork<Notifications> notificationsUnitOfWork, ILogger<TwilioSmsService> logger)
        {
            _settings = settings.Value;
            _genericService = genericService;
            _userManager = userManager;
            _patientsUnitOfWork = patientsUnitOfWork;
            _env = env;
            _configurationSettings = configurationSettings;
            _entityUserNotificationsUnitOfWork = entityUserNotificationsUnitOfWork;
            _userNotificationsUnitOfWork = userNotificationsUnitOfWork;
            _notificationsUnitOfWork = notificationsUnitOfWork;
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        private void LogSmsMessage(string formattedPhoneNumber, string fromPhoneNumber, string message)
        {
            _logger.LogInformation("********************* SMS started here **********************");
            _logger.LogInformation($"To: {formattedPhoneNumber}");
            _logger.LogInformation($"From: {fromPhoneNumber}");
            _logger.LogInformation($"Message: {message}");
            _logger.LogInformation("********************* SMS ended here **********************");
        }

        public async Task<OneOf<Response, string>> SendSms(SmsData smsData, string message, SmsReceiver smsReceiver)
        {
            var isTwilioEnabled = await _configurationSettings.GetSelectedColumnsByCondition(c => c.Key == "IsTwilioEnabled", c => c.Value);
            if (isTwilioEnabled == "false")
                return await _genericService.CreateResponse(ResponseMessages.Disabled, ResponseMessages.DisabledMessagingServices);

            try
            {
                if (smsReceiver != SmsReceiver.None)
                {
                    var smsPhoneNumber = smsData.ToPhoneNumber;
                    var checkOptedInStatus = await _genericService.CheckPhoneNumberStatusAsync(smsPhoneNumber, smsReceiver);
                    if (checkOptedInStatus is not null)
                        return checkOptedInStatus;
                }

                var formattedPhoneNumber = _genericService.FormatPhoneNumberToE164(smsData.ToPhoneNumber);
                if (string.IsNullOrEmpty(formattedPhoneNumber))
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.IncorrectPhoneNumberFormat);

                var formattedMessage = GetSmsLinksServiceByReflection(message);
                LogSmsMessage(formattedPhoneNumber, _settings.FromPhoneNumber, formattedMessage);

                TwilioClient.Init(_settings.AccountSid, _settings.AuthToken);

                var messageOptions = new CreateMessageOptions(new PhoneNumber(formattedPhoneNumber))
                {
                    From = new PhoneNumber(_settings.FromPhoneNumber),
                    Body = formattedMessage,
                    StatusCallback = new Uri(_settings.BaseUrl + "/Users/SmsStatus")
                };
                // Send the message and await the result
                var messageResource = await MessageResource.CreateAsync(messageOptions);

                return messageResource?.Sid ?? "";
            }
            catch (Exception ex)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
            }
        }
        
        //send sms from
        public async Task<OneOf<Response, MessagingResponse>> OptInOptOutTask(string from, string body)
        {
            string[] optOut = { "cancel", "end", "quit", "unsubscribe", "stop", "stopall", "opt - out", "optout", "opt out", "pause" };
            string[] optIn = { "start", "yes", "unstop", "subscripe", "enroll", "startall", "opt - in", "opt in", "resume" };
            string[] help = { "help", "info" };

            var response = new MessagingResponse();

            if (string.IsNullOrEmpty(from))
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotConfirmedPhoneNumber);
            }

            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == from);
            var hash = await _genericService.HashMd5Value(from);
            var patient = await _patientsUnitOfWork.ReadRecordByExpressionAsync(p => p.PhoneNumber == hash);
            var patientExist = await _genericService.CompareInitialValueWithTableHashedValue(from);

            if (user == null && !patientExist)
            {
                response.Message("MedExchange does not support your response. Please call this phone number for support or reply 'help' for supported commands.");
                return response;
            }

            if (user != null && !user.PhoneNumberConfirmed)
            {
                response.Message("Please confirm your phone number first!");
                return response;
            }

            if (string.IsNullOrEmpty(body))
            {
                response.Message("MedExchange does not support your response. Please call this phone number for support or reply 'help' for supported commands.");
                return response;
            }

            body = body.ToLower();

            if (user != null)
            {
                return await HandleOptInOptOut(user, body, optOut, optIn, help);
            }
            else
            {
                return await HandleOptInOptOut(patient, body, optOut, optIn, help);
            }
        }

        public async Task<TwilioStatus> CheckTwilioServiceStatus()
        {
            var isTwilioEnabled =
                await _configurationSettings.GetSelectedColumnsByCondition(c => c.Key == "IsTwilioEnabled",
                    c => c.Value);
            var twilioStatus = new TwilioStatus
            {
                Status = isTwilioEnabled
            };
            return twilioStatus;
        }

        public async Task<Response> ChangeTwilioServiceStatus(TwilioStatus changeStatus)
        {
            if (changeStatus.Status != "true" && changeStatus.Status != "false")
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidStatus);
            }

            var configurationSettings = await _configurationSettings.GetSelectedColumnsByCondition(c => c.Key == "IsTwilioEnabled",
                c => c);
            configurationSettings.Value = changeStatus.Status;
            await _configurationSettings.UpdateAsync(configurationSettings);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Success);
        }

        private async Task<MessagingResponse> HandleOptInOptOut(
        dynamic entity,
        string body,
        string[] optOut,
        string[] optIn,
        string[] help)
        {
            if (optOut.Any(body.Contains))
                return await HandleOptOut(entity);
            if (optIn.Any(body.Contains))
                return await HandleOptIn(entity);
            if (help.Any(body.Contains))
                return HandleHelp();

            return new MessagingResponse().Message("You are currently not subscribed to any notifications.");
        }

        private async Task<MessagingResponse> HandleOptOut(dynamic entity)
        {
            if (!entity.TwilioOptedIn)
                return new MessagingResponse().Message("You are already not receiving SMS messages from MedExchange. If you want to get notified again reply with 'start'.");

            entity.TwilioOptedIn = false;
            await UpdateEntityAsync(entity);
            if (entity is ApplicationUser user)
                await UpdateNotificationPreferences(user, false);
            return new MessagingResponse().Message("You have successfully been unsubscribed from AHS MedExchange notifications. You will not receive any more messages from this number. Reply START to re-subscribe.");
        }

        private async Task<MessagingResponse> HandleOptIn(dynamic entity)
        {
            if (entity.TwilioOptedIn)
                return new MessagingResponse().Message("You are already receiving SMS messages from MedExchange. If you don't want to receive notifications reply with 'stop'.");

            entity.TwilioOptedIn = true;
            await UpdateEntityAsync(entity);

            return new MessagingResponse().Message("You are successfully opted in for messages from AHS MedExchange for account notifications. Message and data rates may apply. Reply Help for additional support. Reply STOP to unsubscribe.");
        }

        private MessagingResponse HandleHelp()
        {
            var url = Routes.GetClientUrl(_env);
            return new MessagingResponse().Message($"Please visit {url} to get support. To opt-in reply START. To opt-out, reply STOP.");
        }

        private async Task UpdateNotificationPreferences(ApplicationUser user, bool enable)
        {
            await UpdateEntityUserNotifications(user.Id, enable);
            await UpdateUserNotifications(user.Id, enable);
        }

        private async Task UpdateEntityUserNotifications(string userId, bool enable)
        {
            var notifications = await _entityUserNotificationsUnitOfWork
                .ReadRecordsByExpressionAsync(eun => eun.EntityUsers.ApplicationUserId == userId);

            if (notifications?.Any() != true) return;

            foreach (var notification in notifications)
            {
                if (!enable)
                {
                    var hasEmail = await _notificationsUnitOfWork.GetSelectedColumnsByCondition(n => n.Id == notification.NotificationId, n => n.HasEmail);
                    if (hasEmail)
                        notification.IsEmailEnabled = true;
                }
            }

            await _entityUserNotificationsUnitOfWork.UpdateRangeAsync(notifications);
        }

        private async Task UpdateUserNotifications(string userId, bool enable)
        {
            var notifications = await _userNotificationsUnitOfWork
                .ReadRecordsByExpressionAsync(un => un.ApplicationUserId == userId);

            if (notifications?.Any() != true) return;

            foreach (var notification in notifications)
            {
                if (!enable)
                {
                    var hasEmail = await _notificationsUnitOfWork.GetSelectedColumnsByCondition(n => n.Id == notification.NotificationId, n => n.HasEmail);
                    if (hasEmail)
                        notification.IsEmailEnabled = true;
                }
            }

            await _userNotificationsUnitOfWork.UpdateRangeAsync(notifications);
        }

        private async Task UpdateEntityAsync(dynamic entity)
        {
            if (entity is ApplicationUser)
            {
                await _userManager.UpdateAsync((ApplicationUser)entity);
            }
            else if (entity is Patients)
            {
                await _patientsUnitOfWork.UpdateAsync((Patients)entity);
            }
        }

        private string GetSmsLinksServiceByReflection(string message)
        {
            var configuration = _serviceProvider.GetService<IConfiguration>();
            var assembly = Assembly.Load("MedExchange.BAL");
            var smsLinksUnitOfWorkType =
                assembly.GetType("MedExchange.BAL.Domains.SmsLinks.Contracts.UnitOfWorks.ISmsLinksUnitOfWork");
            var smsLinksServiceType =
                assembly.GetType("MedExchange.BAL.Domains.SmsLinks.Concretes.Services.SmsLinksService");

            if (smsLinksUnitOfWorkType == null) return message;
            var smsLinksUnitOfWork = _serviceProvider.GetService(smsLinksUnitOfWorkType);

            var constructor = smsLinksServiceType?.GetConstructor(new[]
            {
                smsLinksUnitOfWorkType,
                typeof(IConfiguration),
                typeof(IGenericService)
            });

            if (constructor == null)
                return message;

            var smsLinksService = constructor.Invoke(new[]
            {
                smsLinksUnitOfWork,
                configuration,
                _genericService
            });

            var methodInfo = smsLinksServiceType?.GetMethod("ShortenSmsUrl");
            var result = methodInfo?.Invoke(smsLinksService, new object[] { message });

            if (result is Task<string> task)
            {
                message = task.Result;
            }

            return message;
        }

        public string GetTwilioPhoneNumber()
        {
            return _settings.FromPhoneNumber;
        }
    }
}