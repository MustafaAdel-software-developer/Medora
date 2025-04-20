namespace MedExchange.BAL.Domains.SignalRCapturingSessions.Concretes.Services
{
    public class SignalRCapturingSessionsService : ISignalRCapturingSessionsService
    {
        private readonly ICurrentUser _currentUser;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IGenericService _genericService;
        private readonly IEmailService _emailService;
        private readonly IBaseUnitOfWork<Links> _linksUnitOfWork;
        private readonly ITwilioSmsService _twilioSmsService;
        private readonly INotificationAuditLogUnitOfWork _notificationAuditLogUnitOfWork;
        private readonly IUserService _userService;
        private readonly IHubContext<NotificationHub, INotificationHubClient> _notify;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuthService _authService;
        private readonly IEntityUserService _entityUserService;
        private readonly ISmsLinksService _smsLinksService;


        public SignalRCapturingSessionsService(
                                ICurrentUser currentUser,
                                IWebHostEnvironment webHostEnvironment,
                                IGenericService genericService,
                                IEmailService emailService,
                                IBaseUnitOfWork<Links> linksUnitOfWork,
                                ITwilioSmsService twilioSmsService,
                                INotificationAuditLogUnitOfWork notificationAuditLogUnitOfWork,
                                IUserService userService,
                                IHubContext<NotificationHub, INotificationHubClient> notify,
                                UserManager<ApplicationUser> userManager,
                                IAuthService authService,
                                IEntityUserService entityUserService,
                                ISmsLinksService smsLinksService)
        {
            _currentUser = currentUser;
            _webHostEnvironment = webHostEnvironment;
            _genericService = genericService;
            _emailService = emailService;
            _linksUnitOfWork = linksUnitOfWork;
            _twilioSmsService = twilioSmsService;
            _notificationAuditLogUnitOfWork = notificationAuditLogUnitOfWork;
            _userService = userService;
            _notify = notify;
            _userManager = userManager;
            _authService = authService;
            _entityUserService = entityUserService;
            _smsLinksService = smsLinksService;
        }


        public async Task<OneOf<CaptureSessionViaMobileLinkForReadDto, Response>> GenerateCaptureSessionViaMobileLink(CaptureViaMobileDto dto)
        {
            var userId = _currentUser.GetUserId();
            if (dto.IdentityTypes != FilePropertyName.Document)
            {
                await MarkCaptureSessionsAsExpiredAsync(userId, dto.IdentityTypes);
            }
            var link = new Links
            {
                TokenOrLink = userId,
                LinkType = (LinkType)dto.IdentityTypes,
            };
            await _linksUnitOfWork.CreateAsync(link);

            var expiredAfter = _genericService.GetCaptureViaMobileSessionExpiration().ToString();

            return new CaptureSessionViaMobileLinkForReadDto()
            {
                Id = link.Id,
                Link = $"{Routes.CaptureViaMobile(_webHostEnvironment)}?id={link.Id}",
                ExpiredAfterInMinitues = expiredAfter
            };
        }

        public async Task<Response> SendCaptureViaMobileLink(SendCaptureViaMobileLinkDto dto)
        {
            var globalInfo = await _genericService.GetGlobalInfo();
            var MedExchangeCorporateAddress = globalInfo.MedExchangeCorporateAddress.ToString();

            var link = await
                _linksUnitOfWork.ReadRecordByExpressionAsync(l => l.Id == dto.SessionId);
            if (link is not null)
            {
                var checkExpiredLink = DateTime.UtcNow - link.CreatedAt;
                if (checkExpiredLink.TotalMinutes >= _genericService.GetCaptureViaMobileSessionExpiration())
                {
                    link.IsDeleted = true;
                    await _linksUnitOfWork.UpdateAsync(link);
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LinkExpired);
                }
            }
            else
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LinkExpired);

            var captureLink = $"{Routes.CaptureViaMobile(_webHostEnvironment)}?id={link.Id}";
            captureLink = await _smsLinksService.ShortenSmsUrl(captureLink);
            if (dto.SendTo == LinkType.Sms)
            {

                var smsData = new SmsData { ToPhoneNumber = dto.PhoneNumber };
                var smsMessage = string.Format(dto.FilePropertyName == FilePropertyName.Document ? ResponseMessages.DocumentCaptureViaMobileSms : ResponseMessages.CaptureViaMobileSms, captureLink);
                var smsResult = await _twilioSmsService.SendSms(smsData, smsMessage, SmsReceiver.User);

                if (!smsResult.IsT0 || smsResult.AsT0.Status != ResponseMessages.Disabled)
                {
                    TransmissionStatus finalStatus;
                    string? sid = null;
                    string? errorMessage = null;

                    if (smsResult.IsT0)
                    {
                        var response = smsResult.AsT0;
                        finalStatus = TransmissionStatus.Failed;
                        errorMessage = response.Message;
                    }
                    else if (smsResult.IsT1)
                    {
                        sid = smsResult.AsT1;
                        finalStatus = TransmissionStatus.Sending;
                    }
                    else
                    {
                        finalStatus = TransmissionStatus.Failed;
                        errorMessage = "Unknown SMS result";
                    }

                    var smsNotificationAuditLogDto = new NotificationAuditLogForCreateDto
                    {
                        FromName = ResponseMessages.System,
                        FromEmailOrPhoneNumber = _twilioSmsService.GetTwilioPhoneNumber(),
                        ToType = ToType.Provider,
                        NotificationsType = NotificationsTypes.SMS,
                        Status = finalStatus,
                        TwilioSmsSid = sid,
                        TransmissionError = errorMessage,
                        MessageTitle = dto.FilePropertyName == FilePropertyName.Document ? ResponseMessages.DocumentCapturingSession : ResponseMessages.CompleteYourIdentity,
                        MessageContents = smsMessage,
                        ToEmailsOrPhoneNumber = new List<NotificationAuditLogRecipientEmailOrPhoneNumberDto>
                        {
                            new NotificationAuditLogRecipientEmailOrPhoneNumberDto
                            {
                                EmailOrPhoneNumber = dto.PhoneNumber
                            }
                        }
                    };

                    await _notificationAuditLogUnitOfWork.LogNotificationAsync(smsNotificationAuditLogDto);
                }


                if (smsResult.IsT0 && smsResult.AsT0.Status == ResponseMessages.Error)
                    return smsResult.AsT0;
            }
            else if (dto.SendTo == LinkType.Email)
            {
                var emailMessageToBeFormatted = dto.FilePropertyName == FilePropertyName.Document ? ResponseMessages.DocumentCaptureSessionEmailBody : ResponseMessages.CompleteProviderEmailBody;
                var emailMessage = string.Format(emailMessageToBeFormatted, captureLink, MedExchangeCorporateAddress);
                var message = new EmailSender(new List<string> { dto.Email }, dto.FilePropertyName == FilePropertyName.Document ? ResponseMessages.DocumentCapturingSession : ResponseMessages.CompleteYourIdentity, emailMessage, nameof(emailMessageToBeFormatted));
                var emailResult = await _emailService.SendEmail(message, ToType.Provider);
            }
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.LinkSent);
        }

        public async Task<Response> SendCapturedImage(Guid sessionId, PushCaptureImageDto imageDto)
        {
            var link = await
                _linksUnitOfWork.ReadRecordByExpressionAsync(l => l.Id == sessionId);
            if (link is not null)
            {
                var checkExpiredLink = DateTime.UtcNow - link.CreatedAt;
                if (checkExpiredLink.TotalMinutes >= _genericService.GetCaptureViaMobileSessionExpiration())
                {
                    link.IsDeleted = true;
                    await _linksUnitOfWork.UpdateAsync(link);
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LinkExpired);
                }
            }
            else
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LinkExpired);

            var userId = await _linksUnitOfWork
                .GetSelectedColumnsByCondition(l => l.Id == sessionId, l => l.TokenOrLink);
            var propertyName = await _linksUnitOfWork
                .GetSelectedColumnsByCondition(l => l.Id == sessionId, l => l.LinkType);
            var userConnectionId = await
                _userService
                .GetUserConnectionId(userId);
            if (userConnectionId is not null)
            {
                await _notify.Clients.Group(userId)
               .NotifyProviderTracking(new ProviderTrackingNotification
               {
                   NotifyTo = userId,
                   Action = Constants.DisplayImage,
                   PropertyName = (FilePropertyName)propertyName,
                   Source = imageDto.Image,
                   Side = imageDto.Side,
                   SessionId = sessionId
               });
            }
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Success);
        }

        public async Task<Response> ExpireCaptureViaMobileSession(Guid sessionId)
        {
            var link = await
                _linksUnitOfWork.ReadRecordByExpressionAsync(l => l.Id == sessionId);
            if (link is not null)
            {
                link.IsDeleted = true;
                await _linksUnitOfWork.UpdateAsync(link);
                var userId = link.TokenOrLink;
                var userConnectionId = await _userService.GetUserConnectionId(userId);

                if (userConnectionId is not null)
                {
                    await _notify.Clients.Group(userId)
                            .NotifyProviderTracking(new ProviderTrackingNotification
                            {
                                NotifyTo = userId,
                                Action = Constants.EndCaptureSession,
                                PropertyName = (FilePropertyName)link.LinkType,
                                SessionId = sessionId
                            });
                }
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.ChangesSaved);
            }
            else
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LinkExpired);
        }

        public async Task<OneOf<CaptureViaMobileForReadDto, Response>> GetCaptureViaMobileSession(Guid sessionId)
        {
            var link = await _linksUnitOfWork.ReadRecordByExpressionAsync(l => l.Id == sessionId);
            if (link is not null)
            {
                var checkExpiredLink = DateTime.UtcNow - link.CreatedAt;
                if (checkExpiredLink.TotalMinutes >= _genericService.GetCaptureViaMobileSessionExpiration())
                {
                    link.IsDeleted = true;
                    await _linksUnitOfWork.UpdateAsync(link);
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LinkExpired);
                }
            }
            else
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LinkExpired);

            var user = await _userManager.FindByIdAsync(link.TokenOrLink.ToString());
            if (user == null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UnAuthorized);

            var entityResult = await _entityUserService.GetUserEntitiesById(user.Id);

            if (entityResult.TryPickT0(out var entityUserWithCertification, out var errorResponse))
            {
                var entityId = entityUserWithCertification.Entities.FirstOrDefault()?.EntityId;

                if (entityId == null || entityId == Guid.Empty)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Entity));

                var newAccessToken = await _authService.GenerateJwtToken(
                    _authService.CreateTokenClaims,
                    user,
                    entityId.Value,
                    false,
                    true,
                    null,
                    false
                );

                return new CaptureViaMobileForReadDto
                {
                    IdentityTypes = (FilePropertyName)link.LinkType,
                    ExpiryTime = TimeOnly.FromDateTime(link.CreatedAt.AddMinutes(30)),
                    Token = newAccessToken.Token
                };
            }
            else
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Entity));
            }
        }

        private async Task MarkCaptureSessionsAsExpiredAsync(string userId, FilePropertyName? type)
        {
            var sessionLinks = new List<Links>();
            if (type is null)
                sessionLinks = await _linksUnitOfWork
                .ReadRecordsByExpressionAsync(l => l.TokenOrLink == userId);
            else
                sessionLinks = await _linksUnitOfWork
                    .ReadRecordsByExpressionAsync(l => l.TokenOrLink == userId && l.LinkType == (LinkType)type);

            if (sessionLinks is not null && sessionLinks.Count > 0)
            {
                foreach (var session in sessionLinks)
                    session.IsDeleted = true;

                await _linksUnitOfWork.UpdateRangeAsync(sessionLinks);
            }
        }


    }
}
