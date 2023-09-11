namespace MedExchange.DAL.Concretes.Services.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly IGenericService _genericService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JWT _jwt;
        private readonly IEmailService _emailService;
        private readonly IBaseUnitOfWork<Invitations> _invitationUnitOfWork;
        private readonly IBaseUnitOfWork<EntityUsers> _entityUsersUnitOfWork;
        private readonly IBaseUnitOfWork<Entity> _entityUnitOfWork;
        private readonly IBaseUnitOfWork<RefreshToken> _refreshTokenUnitOfWork;
        private readonly IBaseUnitOfWork<Identifications> _identificationsUnitOfWork;
        private readonly IDataProtectorService _dataProtectionService;
        private readonly IBaseUnitOfWork<DueDiligenceVerificationQueues> _dueDiligenceVerificationQueuesUnitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly ApplicationDbContext _dbContext;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IGraphService _graphService;
        private readonly IDataProtectorService _dataProtectorService;
        private readonly Authentication _authentication;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1);
        private readonly IUserJourneyService _userJourneyService;
        private readonly IBaseUnitOfWork<PhoneNumbersConfirmation> _phoneNumbersConfirmationUnitOfWork;
        private readonly IBaseUnitOfWork<Notifications> _notificationsUnitOfWork;
        private readonly IBaseUnitOfWork<UserNotifications> _userNotificationsUnitOfWork;
        private readonly IBaseUnitOfWork<EntityUserNotifications> _entityUserNotificationsUnitOfWork;
        private readonly ITwilioSmsService _twilioSmsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IBaseUnitOfWork<RegisterationCode> _registerationCode;
        private readonly IFileService _fileService;
        private readonly IServiceProvider _serviceProvider;
        private readonly IBaseUnitOfWork<EntityUserPreferences> _entityUserPreferencesUnitOfWork;

        public AuthService(UserManager<ApplicationUser> userManager,
            IOptions<JWT> jwt,
            IGenericService genericService,
            IEmailService emailService,
            IBaseUnitOfWork<Invitations> invitationUnitOfWork,
            IBaseUnitOfWork<EntityUsers> entityUsersUnitOfWork,
            IBaseUnitOfWork<RefreshToken> refreshTokenUnitOfWork,
            IBaseUnitOfWork<Entity> entityUnitOfWork,
            ICurrentUser currentUser,
            ApplicationDbContext dbContext,
            IGraphService graphService,
            RoleManager<ApplicationRole> roleManager,
            IDataProtectorService dataProtectorService,
            IBaseUnitOfWork<Identifications> identificationsUnitOfWork,
            IBaseUnitOfWork<DueDiligenceVerificationQueues> dueDiligenceVerificationQueuesUnitOfWork,
            IOptions<Authentication> authentication,
            IWebHostEnvironment webHostEnvironment,
            IUserJourneyService userJourneyService,
            IBaseUnitOfWork<PhoneNumbersConfirmation> phoneNumbersConfirmationUnitOfWork,
            ITwilioSmsService twilioSmsService,
            IDataProtectorService dataProtectionService,
            IBaseUnitOfWork<Notifications> notificationsUnitOfWork,
            IBaseUnitOfWork<EntityUserPreferences> entityUserPreferencesUnitOfWork,
            IBaseUnitOfWork<UserNotifications> userNotificationsUnitOfWork, IServiceProvider serviceProvider,
            IBaseUnitOfWork<EntityUserNotifications> entityUserNotificationsUnitOfWork,
            IBaseUnitOfWork<RegisterationCode> registerationCode, IFileService fileService, IHttpContextAccessor httpContextAccessor = null)
        {
            _userManager = userManager;
            _jwt = jwt.Value;
            _genericService = genericService;
            _emailService = emailService;
            _invitationUnitOfWork = invitationUnitOfWork;
            _entityUsersUnitOfWork = entityUsersUnitOfWork;
            _refreshTokenUnitOfWork = refreshTokenUnitOfWork;
            _entityUnitOfWork = entityUnitOfWork;
            _currentUser = currentUser;
            _dbContext = dbContext;
            _roleManager = roleManager;
            _graphService = graphService;
            _dataProtectorService = dataProtectorService;
            _identificationsUnitOfWork = identificationsUnitOfWork;
            _dueDiligenceVerificationQueuesUnitOfWork = dueDiligenceVerificationQueuesUnitOfWork;
            _authentication = authentication.Value;
            _webHostEnvironment = webHostEnvironment;
            _userJourneyService = userJourneyService;
            _phoneNumbersConfirmationUnitOfWork = phoneNumbersConfirmationUnitOfWork;
            _twilioSmsService = twilioSmsService;
            _dataProtectionService = dataProtectionService;
            _notificationsUnitOfWork = notificationsUnitOfWork;
            _userNotificationsUnitOfWork = userNotificationsUnitOfWork;
            _entityUserNotificationsUnitOfWork = entityUserNotificationsUnitOfWork;
            _httpContextAccessor = httpContextAccessor;
            _registerationCode = registerationCode;
            _fileService = fileService;
            _serviceProvider = serviceProvider;
            _entityUserPreferencesUnitOfWork = entityUserPreferencesUnitOfWork;
        }

        public async Task<OneOf<AuthResponse, Response>> RegisterAsync(RegisterDto dto, InvitationsData? invitations)
        {
            var isCodeVerified = false;
            await _genericService.ValidateDto(dto);
            var prodEnv = _genericService.CheckEnvironment();
            if (!prodEnv)
            {
                if (dto.RegistrationCode.IsNullOrEmpty())
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.RegistrationCodeRequired);
                var isCodeValid = await _registerationCode.ReadRecordByExpressionAsync(r => r.Code == dto.RegistrationCode && r.IsUsed == false);
                if (isCodeValid is null)
                {
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidRegistrationCode);
                }
                isCodeVerified = true;
            }
            var EntityUserRole = Roles.None;
            var userExistsByEmail = await _genericService.CheckUserExistsByEmail(dto.Email, false);
            if (userExistsByEmail is not null) return userExistsByEmail;
            var userExistsByPhoneNumber = await _genericService.CheckUserExistsByPhoneNumber(dto.PhoneNumber);
            if (userExistsByPhoneNumber is not null) return userExistsByPhoneNumber;
            var user = dto.Adapt<ApplicationUser>();
            user.VerificationCode = _genericService.GenerateVerificationCode(6);
            user.VerificationCodeCreatedAt = DateTime.UtcNow;
            await SetCustomUserProperties(dto, user);
            var isEntityExist = false;
            var isInvitationExist = false;
            var invitation = new Invitations();
            var phoneNumberRec = new PhoneNumbersConfirmation();
            if (invitations.EntityId != null)
            {
                var entityIsExists = await _genericService.GetRecordExist(_entityUnitOfWork, e => e.Id == Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId)));
                if (entityIsExists.IsT0)
                {
                    isEntityExist = true;
                    var invitedProvider = false;
                    if (invitations.IsProvider is not null)
                        invitedProvider = bool.Parse(_dataProtectorService.UnprotectData(invitations.IsProvider));
                    var staffRole = (Roles)Enum.Parse(typeof(Roles), _dataProtectorService.UnprotectData(invitations.StaffRole.ToString()));
                    EntityUserRole = staffRole;
                    var invitDate = DateTime.Parse(_dataProtectorService.UnprotectData(invitations.InvitationDate.ToString()));

                    var invitationResult = invitedProvider ?
                        await _genericService.GetRecordExist(_invitationUnitOfWork,
                        i => i.EntityId == entityIsExists.AsT0.Id
                        && i.ApplicationUserId == null && i.InvitedUserEmail == dto.Email
                        && i.InvitationDate == invitDate
                        && i.IsProvider == invitedProvider
                        && i.StaffRole == (Roles)Enum.Parse(typeof(Roles), _dataProtectorService.UnprotectData(invitations.StaffRole.ToString())))

                        : await _genericService.GetRecordExist(_invitationUnitOfWork,
                        i => i.EntityId == entityIsExists.AsT0.Id
                        && i.ApplicationUserId == null && i.InvitedUserEmail == dto.Email
                        && i.InvitationDate == invitDate
                        && i.StaffRole == staffRole);
                    if (invitationResult.IsT1)
                        return invitationResult.AsT1;
                    invitation = invitationResult.AsT0;
                    if (invitation is not null)
                    {
                        isInvitationExist = true;
                        user.EmailConfirmed = true;
                        var invitedUserResult = await _userManager.CreateAsync(user, dto.Password);
                        await CreateRegisteredUserNotifications(user.Id);
                        await AuditLogForRegister(user, invitations.EntityId, true);
                        var entityUser = new EntityUsers
                        {
                            ApplicationUserId = user.Id,
                            EntityId = Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId)),
                            IsApproved = true,
                            CreatedAt = DateTime.UtcNow,
                            LastCertifiedDate = DateTime.UtcNow,
                            IsCertified = true,
                            IsEnabled = true,
                        };
                        await _entityUsersUnitOfWork.CreateAsync(entityUser);
                        await CreateUserNotificationsInPractice(entityUser.Id);
                        invitation.ApplicationUserId = user.Id;
                        invitation.JoiningDate = DateTime.UtcNow;
                        await _invitationUnitOfWork.UpdateAsync(invitation);
                        user.EmailConfirmed = true;
                        await _userManager.UpdateAsync(user);
                        var roleName = Enum.GetName(typeof(Roles), invitation.StaffRole);
                        var role = _roleManager.FindByNameAsync(roleName).Result;
                        var userRole = new ApplicationUserRole
                        {
                            UserId = user.Id,
                            EntityId = Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId)),
                            RoleId = role.Id,
                            CreatedAt = DateTime.UtcNow,
                            IsEnabled = true
                        };
                        _dbContext.Add(userRole);
                        await _dbContext.SaveChangesAsync();
                    }
                    else
                    {
                        return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.YourEntityDoesNotSentAnyInvitations);
                    }
                }
                else if (entityIsExists.IsT1)
                {
                    return entityIsExists.AsT1;
                }
            }
            else
            {
                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    await CreateRegisteredUserNotifications(user.Id);
                await AuditLogForRegister(user, invitations.EntityId, false);
            }
            if (isCodeVerified)
            {
                var updateRegistrationCode = await UpdateRegistrationCodeStatus(dto.RegistrationCode);
                if (updateRegistrationCode.Status == ResponseMessages.Error)
                    return updateRegistrationCode;
            }

            var entityId = invitations.EntityId != null ? Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId)) : Guid.Empty;
            var token = await GenerateJwtToken(CreateTokenClaims, user, entityId, false, true, null, false);
            return new AuthResponse
            {
                Status = ResponseMessages.Success,
                Message = ResponseMessages.Created(ResponseMessages.User),
                UserId = user.Id,
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                Email = user.Email,
                IsAuthenticated = false,
                EntityExist = isEntityExist,
                InvittionExist = isInvitationExist,
                Token = token.Token,
                AccessTokenExpiresAt = token.AccessTokenExpiresAt,
                RefreshToken = token.RefreshToken,
                RefreshTokenExpiresAt = token.RefreshTokenExpiresAt,
                IsInvitedAsAProvider = invitation.IsProvider,
                EntityUserRole = EntityUserRole
            };
        }

        public async Task<OneOf<AuthResponse, Response>> RegisterSystemAdminAsync(SystemAdminRegisterDto dto)
        {
            var invitationresult = await _genericService.GetRecordExist(_invitationUnitOfWork, i => i.InvitedUserEmail == dto.Email && i.EntityId == Guid.Empty);
            if (invitationresult.IsT1)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserNotInvited);
            var invitation = invitationresult.AsT0;

            if (invitation.Status == Status.Declined)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.YouAlreadyDeclinedYourInvitation);

            await _genericService.ValidateDto(dto);
            var userExistsByEmail = await _genericService.CheckUserExistsByEmail(dto.Email, true);
            if (userExistsByEmail is not null) return userExistsByEmail;
            var user = dto.Adapt<ApplicationUser>();
            var adaptedRegistrationDtoDto = dto.Adapt<RegisterDto>();
            await SetCustomUserProperties(adaptedRegistrationDtoDto, user);
            user.EmailConfirmed = true;
            user.IsAdmin = true;
            user.IsEnabled = true;
            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserCreationFailed);

            var roleName = Enum.GetName(typeof(Roles), 2);
            var role = _roleManager.FindByNameAsync(roleName).Result;
            var userRole = new ApplicationUserRole
            {
                UserId = user.Id,
                EntityId = Guid.Empty,
                RoleId = role.Id,
                CreatedAt = DateTime.UtcNow,
                IsEnabled = true
            };
            _dbContext.Add(userRole);
            await _dbContext.SaveChangesAsync();
            invitation.ApplicationUserId = user.Id;
            invitation.Status = Status.Approved;
            invitation.JoiningDate = DateTime.UtcNow;
            await _invitationUnitOfWork.UpdateAsync(invitation);
            await AuditLogForRegister(user, Guid.Empty.ToString(), false);

            await CreateRegisteredSystemAdminNotifications(user.Id);
            var token = await GenerateJwtToken(CreateTokenClaims, user, Guid.Empty, false, true, null, false);
            return new AuthResponse
            {
                Status = ResponseMessages.Success,
                Message = ResponseMessages.Created(ResponseMessages.User),
                UserId = user.Id,
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                Email = user.Email,
                IsAuthenticated = true,
                Token = token.Token,
                AccessTokenExpiresAt = token.AccessTokenExpiresAt,
                RefreshToken = token.RefreshToken,
                RefreshTokenExpiresAt = token.RefreshTokenExpiresAt,
            };
        }

        public async Task<OneOf<AuthResponse, Response>> Login(TokenRequestDto dto, bool isSysAdmin)
        {
            await _genericService.ValidateDto(dto);
            var result = await _genericService.GetUserByEmail(dto.Email, isSysAdmin, true);
            if (result.IsT1)
                return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.InvalidCredentials };
            var user = result.AsT0;
            var isAdmin = user.IsAdmin;
            if (isAdmin == true && !user.IsEnabled)
                return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.InvalidCredentials };
            if (isAdmin == false && isSysAdmin == true)
                return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.InvalidCredentials };
            if (isAdmin == true && isSysAdmin == false)
                return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.InvalidCredentials };
            if (!await _userManager.CheckPasswordAsync(user, dto.Password))
                return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.InvalidCredentials };
            if (!user.EmailConfirmed)
                return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.EmailMustBeConfirmed, Email = dto.Email };

            var entityUser = await _entityUsersUnitOfWork.ReadRecordByExpressionAsync(eu =>
                eu.ApplicationUserId == user.Id &&
                eu.Preferences.Any(p => p.Key == "IsDefaultPractice" && p.Value == "1"));

            var entityId = entityUser?.EntityId ?? Guid.Empty;
            DashboardView? lastDashboardView = null;

            var entity = await _entityUnitOfWork.ReadRecordByExpressionAsync(e => e.Id == entityId);
            if(entityUser is not null)
            {
                var lastDashboardPref = await _entityUserPreferencesUnitOfWork
               .ReadRecordByExpressionAsync(e =>
                   e.EntityUserId == entityUser.Id &&
                   e.Key == "LastDashboardView");

                entityUser.LastLoginTime = DateTime.UtcNow;
                await _entityUsersUnitOfWork.UpdateAsync(entityUser);


                if (lastDashboardPref is not null &&
                    Enum.TryParse(lastDashboardPref.Value, out DashboardView parsedView))
                {
                    lastDashboardView = parsedView;
                }
            }
           

            var tokenResponse = await GenerateJwtToken(
                CreateTokenClaims, user, entityId, false, true, null, false);

            tokenResponse.LastDashboardView = lastDashboardView;

            return tokenResponse;
        }

        public async Task<OneOf<AuthResponse, Response>> RefreshToken(Guid entityId, RefreshTokenDto dto)
        {
            try
            {
                await _semaphore.WaitAsync();
                try
                {
                    if (dto.RefreshToken is null)
                        return new AuthResponse { Status = ResponseMessages.Error, IsAuthenticated = false, Errors = ResponseMessages.ExpiredToken };
                    var storedToken = await _refreshTokenUnitOfWork.ReadRecordByExpressionAsync(r => r.Token == dto.RefreshToken);
                    if (storedToken is null || storedToken.ExpiresAt < DateTime.UtcNow)
                        return new AuthResponse { Status = ResponseMessages.Error, IsAuthenticated = false, Errors = ResponseMessages.ExpiredToken };
                    if (storedToken.IsUsed || storedToken.IsRevoked)
                        return new AuthResponse { Status = ResponseMessages.Error, IsAuthenticated = false, Errors = ResponseMessages.RefreshTokenDoesNotExistOrInvalidToken };
                    string? impersonatedBy = Guid.TryParse(dto.ImpersonatedBy, out Guid parsedGuid) ? parsedGuid.ToString() : null;
                    if (impersonatedBy is not null)
                    {
                        var isImpersonatedByIsAdmin = _userManager
                            .Users
                            .Any(u => u.Id == impersonatedBy.ToString() && u.IsAdmin);

                        if (!isImpersonatedByIsAdmin)
                            return new AuthResponse { Status = ResponseMessages.Error, IsAuthenticated = false, Errors = ResponseMessages.NotFound(ResponseMessages.SystemAdmin) };
                    }
                    //if (storedToken.ExpiresAt < DateTime.UtcNow)
                    //    return new AuthResponse { Status = ResponseMessages.Error, IsAuthenticated = false, Errors = ResponseMessages.ExpiredToken };
                    storedToken.IsUsed = true;
                    storedToken.IsRevoked = true;
                    storedToken.ExpiresAt = DateTime.UtcNow.AddMinutes(1);
                    await _refreshTokenUnitOfWork.UpdateAsync(storedToken);
                    var result = await _genericService.GetUserById(storedToken.ApplicationUserId, true);
                    if (result.IsT1) return result.AsT1;
                    var user = result.AsT0;
                    bool isCompletedRegister;
                    if (user.Gender == 0)
                        isCompletedRegister = false;
                    else
                        isCompletedRegister = true;

                    if (entityId != Guid.Empty)
                    {
                        var entity = await _entityUnitOfWork
                            .ReadUntrackedEntities()
                            .Where(e => e.Id == entityId && e.IsEnabled == true)
                            .FirstOrDefaultAsync();
                        if (entity is null)
                            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidEntityId);
                        var entityUserResult = await CheckEntityUserExist(entityId, storedToken.ApplicationUserId);
                        if (entityUserResult.IsT1)
                            return entityUserResult.AsT1;
                        return await GenerateJwtToken(CreateTokenClaims, user, entityId, false, isCompletedRegister, impersonatedBy, false);
                    }
                    else
                    {
                        return await GenerateJwtToken(CreateTokenClaims, user, Guid.Empty, false, isCompletedRegister, impersonatedBy, false);
                    }
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            catch (Exception ex)
            {
                return new AuthResponse { Status = ResponseMessages.Error, IsAuthenticated = false, Message = ex.Message };
            }
        }

        public async Task<OneOf<AuthResponse, Response>> GetEntityToken(Guid entityId, DashboardView dashboardView)
        {
            var entity = await _entityUnitOfWork.ReadRecordByExpressionAsync(e => e.Id == entityId && e.IsEnabled == true);
            if (entity is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidEntityId);
            var user = await _userManager.FindByIdAsync(_currentUser.GetUserId());
            var entityUserResult = await CheckEntityUserExist(entityId, user.Id);
            if (entityUserResult.IsT1)
                return entityUserResult.AsT1;
            var entityUserRecord = entityUserResult.AsT0;

            var lastDashboardPref = await _entityUserPreferencesUnitOfWork
                .ReadRecordByExpressionAsync(p =>
                p.EntityUserId == entityUserRecord.Id &&
                p.Key == "LastDashboardView");

            if (lastDashboardPref is null || lastDashboardPref.Value != dashboardView.ToString())
            {
                var dtoType = Type.GetType("MedExchange.BAL.Domains.EntityUserPreferences.Dtos.UserPreferenceForCreateOrUpdateDto, MedExchange.BAL");

                var dtoInstance = Activator.CreateInstance(dtoType);
                dtoType.GetProperty("EntityUserId")?.SetValue(dtoInstance, entityUserRecord.Id);
                dtoType.GetProperty("Key")?.SetValue(dtoInstance, "LastDashboardView");
                dtoType.GetProperty("Value")?.SetValue(dtoInstance, ((int)dashboardView).ToString());

                var balAssembly = Assembly.Load("MedExchange.BAL");
                var uowInterfaceType = balAssembly.GetType("MedExchange.BAL.Domains.EntityUserPreferences.Contracts.UnitOfWorks.IEntityUserPreferencesUnitOfWork");
                var uowInstance = _serviceProvider.GetService(uowInterfaceType);
                var method = uowInterfaceType.GetMethod("ChangeUserPreferences");
                var task = (Task)method.Invoke(uowInstance, new object[] { dtoInstance });
                await task;
            }
            entityUserRecord.LastLoginTime = DateTime.UtcNow;
            await _entityUsersUnitOfWork.UpdateAsync(entityUserRecord);
            return await GenerateJwtToken(CreateTokenClaims, user, entityId, false, true, null, false);
        }

        public async Task<OneOf<AuthResponse, Response>> LogOut(RefreshTokenDto dto)
        {
            var userId = _currentUser.GetUserId();
            if (userId is not null)
            {
                var result = await _genericService.GetUserById(userId, true);
                if (result.IsT1) return result.AsT1;
                var jti = _currentUser.GetJTI();
                var currentUserRefreshToken = await _refreshTokenUnitOfWork
                   .ReadRecordByExpressionAsync(r => r.Token == dto.RefreshToken && r.JwtId == jti);
                if (currentUserRefreshToken != null)
                {
                    currentUserRefreshToken.ExpiresAt = DateTime.UtcNow.AddMinutes(-1);
                    currentUserRefreshToken.IsRevoked = true;
                    currentUserRefreshToken.IsUsed = true;
                    await _refreshTokenUnitOfWork.UpdateAsync(currentUserRefreshToken);
                }
                else
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.Invalid);
                var user = result.AsT0;
                //user.ExpiresAllTokensIssuedBefore = DateTime.UtcNow;
                //var updateResult = await _userManager.UpdateAsync(user);
                var userNameFormat = new NamingFormatter()
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    NamingFormatterType = "FL"
                };
                var auditLog = new AuditLog
                {
                    UserId = user.Id,
                    Username = userNameFormat.ToString(),
                    Action = "LogOut",
                    EntityName = typeof(ApplicationUser).Name,
                    Timestamp = DateTime.UtcNow,
                };
                _dbContext.Add(auditLog);
                await _dbContext.SaveChangesAsync();
                //if (updateResult.Succeeded)
                return new AuthResponse { Status = ResponseMessages.Success, Message = ResponseMessages.YouLoggedOutSuccessfully, IsAuthenticated = false };
            }
            return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.AuthenticationRequired, IsAuthenticated = false };
        }

        public async Task<AuthResponse> SendPasswordRecoveryEmail(string email, bool isAdmin)
        {
            var result = await _genericService.GetUserByEmail(email, isAdmin, true);
            if (result.IsT1)
                return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.InvalidCredentials };
            var user = result.AsT0;
            if (user is not null && user.PasswordHash is null)
                return new AuthResponse
                {
                    Status = ResponseMessages.Error,
                    Message = ResponseMessages.CannotForgotExternalUserPassword,
                };
            return await _emailService.SendPasswordResetAsync(email, isAdmin);
        }

        public async Task<OneOf<AuthResponse, Response>> SendEmailConfirmationAsync(AuthResponse result)
        {
            return await _emailService.SendEmailConfirmation(result);
        }

        public async Task<OneOf<AuthResponse, Response>> ResetPassword(ResetPasswordDto resetPassword, bool isAdmin)
        {
            var result = await _genericService.GetUserByEmail(resetPassword.Email, isAdmin, true);
            if (result.IsT1) return result.AsT1;
            var user = result.AsT0;

            var resetPassReasult = await _userManager.ResetPasswordAsync(user, resetPassword.Token, resetPassword.Password);
            if (!resetPassReasult.Succeeded)
                return new AuthResponse { Status = ResponseMessages.Error, Message = ResponseMessages.InvalidToken, IsAuthenticated = false };
            return new AuthResponse { Status = ResponseMessages.Success, Message = ResponseMessages.YourPasswordHasBeenSuccessfullyUpdated, IsAuthenticated = true };
        }

        public async Task<OneOf<AuthResponse, Response>> ExternalLogin(ExternalAuthDto dto, InvitationsData? invitations)
        {
            var payload = new ExternalAuthReadDto();
            if (dto.Provider == "GOOGLE")
            {
                var googleClaims = await VerifyGoogleToken(dto);
                if (googleClaims == null)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidExternalAuthentication);
                payload = googleClaims;
                payload.UserName = googleClaims.Email;
            }
            if (dto.Provider == "MICROSOFT")
            {
                bool isValidClientId = await ValidateJwtTokenAndClientId(dto.IdToken);

                if (!isValidClientId)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidExternalAuthentication);

                var validationResult = await _graphService.ValidateToken(dto.AccessToken);

                if (!validationResult.IsSuccessStatusCode) return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidExternalAuthentication);

                payload = await ExtractUserInfoFromToken(validationResult);
            }
            bool isNew = false;
            var returnLink = string.Empty;
            var invitation = new Invitations();
            var info = new UserLoginInfo(dto.Provider, payload.Subject, dto.Provider);
            var user = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
            var normalLoginUserExist = await _userManager
                .Users
                .Where(u => u.Email == payload.Email && !u.IsAdmin)
                .FirstOrDefaultAsync();
            if (normalLoginUserExist != null && normalLoginUserExist.PasswordHash is not null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.IdentityExternalProviderMismatch);
            if (invitations.EntityId != null)
            {
                var entityIsExists = await _genericService.GetRecordExist(_entityUnitOfWork, e => e.Id == Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId)));
                if (entityIsExists.IsT0)
                {
                    var invitedProvider = false;
                    if (invitations.IsProvider is not null)
                        invitedProvider = bool.Parse(_dataProtectorService.UnprotectData(invitations.IsProvider));
                    var invitationResult = invitedProvider ?
                        await _genericService.GetRecordExist(_invitationUnitOfWork,
                        i => i.EntityId == Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId))
                        && i.ApplicationUserId == null && i.Id == Guid.Parse(_dataProtectorService.UnprotectData(invitations.InvitationId)) &&
                        i.InvitationDate == DateTime.Parse(_dataProtectorService.UnprotectData(invitations.InvitationDate.ToString()))
                        && i.IsProvider == invitedProvider
                        && i.StaffRole == (Roles)Enum.Parse(typeof(Roles), _dataProtectorService.UnprotectData(invitations.StaffRole.ToString())))

                        : await _genericService.GetRecordExist(_invitationUnitOfWork,
                        i => i.EntityId == Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId))
                        && i.ApplicationUserId == null && i.Id == Guid.Parse(_dataProtectorService.UnprotectData(invitations.InvitationId)) &&
                        i.InvitationDate == DateTime.Parse(_dataProtectorService.UnprotectData(invitations.InvitationDate.ToString()))
                        && i.StaffRole == (Roles)Enum.Parse(typeof(Roles), _dataProtectorService.UnprotectData(invitations.StaffRole.ToString())));
                    if (invitationResult.IsT1)
                        return invitationResult.AsT1;
                    invitation = invitationResult.AsT0;
                    if (invitation is not null)
                    {
                        if (invitation.InvitedUserEmail != payload.Email)
                            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotTheInvitedEmail);
                    }
                    else
                    {
                        return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.YourEntityDoesNotSentAnyInvitations);
                    }
                }
                else if (entityIsExists.IsT1)
                {
                    return entityIsExists.AsT1;
                }
            }
            if (user == null)
            {
                user = await _userManager
                        .Users
                        .Where(u => u.Email == payload.Email && !u.IsAdmin)
                        .FirstOrDefaultAsync();
                if (user == null)
                {
                    isNew = true;
                    user = new ApplicationUser
                    {
                        Email = payload.Email,
                        FirstName = payload.GivenName.Replace(" ", ""),
                        UserName = payload.UserName.Replace(" ", ""),
                        EmailConfirmed = true
                    };
                    if (payload.FamilyName is not null)
                        user.LastName = payload.FamilyName.Replace(" ", "");
                    await _userManager.CreateAsync(user);
                    await _userManager.AddLoginAsync(user, info);
                }
            }
            else
                isNew = false;
            if (invitations.EntityId is not null)
            {
                await AuditLogForRegister(user, invitations.EntityId, true);
                var entityUser = new EntityUsers
                {
                    ApplicationUserId = user.Id,
                    EntityId = Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId)),
                    IsApproved = true,
                    CreatedAt = DateTime.UtcNow,
                    LastCertifiedDate = DateTime.UtcNow,
                    IsCertified = true,
                    IsEnabled = true,
                };
                await _entityUsersUnitOfWork.CreateAsync(entityUser);
                invitation.ApplicationUserId = user.Id;
                invitation.JoiningDate = DateTime.UtcNow;
                await _invitationUnitOfWork.UpdateAsync(invitation);
                var roleName = Enum.GetName(typeof(Roles), invitation.StaffRole);
                var role = _roleManager.FindByNameAsync(roleName).Result;
                var userRole = new ApplicationUserRole
                {
                    UserId = user.Id,
                    EntityId = Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId)),
                    RoleId = role.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsEnabled = true
                };
                _dbContext.Add(userRole);
                await _dbContext.SaveChangesAsync();
                returnLink = await GetInviteStaffCompleteRegistrationLink(invitations);
            }
            bool isCompletedRegister;
            if (user.Gender == 0)
                isCompletedRegister = false;
            else
                isCompletedRegister = true;


            var entityUserLogin = await _entityUsersUnitOfWork.ReadRecordByExpressionAsync(eu =>
                eu.ApplicationUserId == user.Id &&
                eu.Preferences.Any(p => p.Key == "IsDefaultPractice" && p.Value == "1"));

            var entityId = entityUserLogin?.EntityId ?? Guid.Empty;
            DashboardView? lastDashboardView = null;

            var entity = await _entityUnitOfWork.ReadRecordByExpressionAsync(e => e.Id == entityId);
            if (entityUserLogin is not null)
            {
                var lastDashboardPref = await _entityUserPreferencesUnitOfWork
               .ReadRecordByExpressionAsync(e =>
                   e.EntityUserId == entityUserLogin.Id &&
                   e.Key == "LastDashboardView");


                if (lastDashboardPref is not null &&
                    Enum.TryParse(lastDashboardPref.Value, out DashboardView parsedView))
                {
                    lastDashboardView = parsedView;
                }
            }
            var authResponse = await GenerateJwtToken(CreateTokenClaims, user, entityId, isNew, isCompletedRegister, null, false);
            authResponse.RegisterationReturnLink = returnLink;
            return authResponse;
        }

        public async Task<AuthResponse> GenerateJwtToken(Func<ApplicationUser, Guid, bool, bool, string?, Task<List<Claim>>> createTokenClaims, ApplicationUser user,
           Guid entityId, bool isNew, bool isCompletedRegister, string? impersonatedBy, bool isNewProviderInvite)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
            if (impersonatedBy.IsNullOrEmpty())
            {
                if (_httpContextAccessor.HttpContext?.Request.Path == "/Entities/EndEntityImpersonation")
                    impersonatedBy = null;
                else
                {
                    var impersonatedByFromOldToken = _currentUser.ImpersonatedBy();
                    if (!impersonatedByFromOldToken.IsNullOrEmpty())
                        impersonatedBy = impersonatedByFromOldToken;
                }
            }
            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: await createTokenClaims(user, entityId, isNew, isCompletedRegister, impersonatedBy),
                expires: DateTime.UtcNow.AddMinutes(_jwt.ExpiryinMinutes),
                signingCredentials: signingCredentials);

            var JwtToken = jwtTokenHandler.WriteToken(jwtSecurityToken);
            var refreshToken = new RefreshToken();

            refreshToken.JwtId = jwtSecurityToken.Id;
            refreshToken.Token = GenerateRefreshToken(32);
            refreshToken.IsRevoked = false;
            refreshToken.IsUsed = false;
            refreshToken.ApplicationUserId = user.Id;
            await _refreshTokenUnitOfWork.CreateAsync(refreshToken);
            var userNameFormat = new NamingFormatter()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                NamingFormatterType = "FL"
            };
            var auditLog = new AuditLog
            {
                UserId = user.Id,
                Username = userNameFormat.ToString(),
                Action = "Login",
                EntityName = typeof(ApplicationUser).Name,
                Timestamp = DateTime.UtcNow,
            };
            await _dbContext.AddAsync(auditLog);
            await _dbContext.SaveChangesAsync();
            return new AuthResponse()
            {
                UserId = user.Id,
                Status = ResponseMessages.Success,
                Message = ResponseMessages.YouLogInSuccessfully,
                IsNew = isNew,
                IsCompletedRegister = isCompletedRegister,
                IsAuthenticated = true,
                Email = user.Email,
                Token = JwtToken,
                AccessTokenExpiresAt = jwtSecurityToken.ValidTo,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiresAt = refreshToken.ExpiresAt,
                Errors = null,
                IsInvitedAsAProvider = isNewProviderInvite
            };
        }

        public string GenerateMiniJwtToken(string orderId)
        {
            // Set expiration time to one hour from now
            DateTime expirationTime = DateTime.UtcNow.AddHours(1);

            // Serialize the orderId, providerId, and expiration time into a JSON object
            var payload = new
            {
                orderId,
                expirationTime = expirationTime.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            // Convert payload to JSON string
            string payloadJson = JsonConvert.SerializeObject(payload);
            // Encode the JSON payload using Base64
            byte[] bytes = Encoding.UTF8.GetBytes(payloadJson);
            string base64EncodedPayload = Convert.ToBase64String(bytes);

            return base64EncodedPayload;
        }

        public string GenerateAuthHash(string providerId)
        {
            // Set expiration time to one hour from now
            DateTime orderDate = DateTime.UtcNow;

            // Serialize the orderId, providerId, and expiration time into a JSON object
            var payload = new
            {
                providerId,
                orderDate
            };

            // Convert payload to JSON string
            string payloadJson = JsonConvert.SerializeObject(payload);

            // Compute MD5 hash of the JSON payload
            using (MD5 md5 = MD5.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(payloadJson);
                byte[] hashBytes = md5.ComputeHash(bytes);
                string hashString = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

                return hashString;
            }
        }

        public async Task<List<Claim>> CreateTokenClaims(ApplicationUser user, Guid entityId, bool isNew, bool isCompletedRegister, string? impersonatedBy)
        {
            var userName = string.Empty;
            var userNameFormat = new NamingFormatter()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                NamingFormatterType = "FL"
            };
            if (!string.IsNullOrEmpty(user.FirstName) && !string.IsNullOrEmpty(user.LastName))
                userName = userNameFormat.ToString();
            var environment = _genericService.CheckEnvironment();

            var userImage = "";
            if (user.UserImage != null)
            {
                var file = await _fileService.GetFileAsync((Guid)user.UserImage);
                userImage = file.AsT0;
            }
            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, userName),
                new Claim(JwtRegisteredClaimNames.Iat, new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("IsNew", isNew.ToString()),
                new Claim("HasPin", user.PinCode!=null? true.ToString():false.ToString()),
                new Claim ("IsPhoneVerified", user.PhoneNumberConfirmed.ToString()),
                new Claim("ProfilePicture", userImage),
            };
            if (impersonatedBy is not null)
                authClaims.Add(new Claim("ImpersonatedBy", impersonatedBy, ClaimValueTypes.String));
            else
                authClaims.Add(new Claim("ImpersonatedBy", "NULL", ClaimValueTypes.String));
            var userLogins = await _userManager.GetLoginsAsync(user);
            if (userLogins.Count > 0 && user.PasswordHash is null)
                authClaims.Add(new Claim("IsExternalLogin", "True", ClaimValueTypes.String));
            else
                authClaims.Add(new Claim("IsExternalLogin", "False", ClaimValueTypes.String));
            if (user.FirstName is not null)
                authClaims.Add(new Claim("FirstName", user.FirstName));
            if (user.IsAdmin)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, "SystemAdministrator", ClaimValueTypes.String));
            }
            else
            {
                authClaims.Add(new Claim("IsCompletedRegister", isCompletedRegister.ToString()));
            }

            if (user.LastName is not null)
                authClaims.Add(new Claim("LastName", user.LastName));
            if (user.PhoneNumber is not null)
                authClaims.Add(new Claim("PhoneNumber", user.PhoneNumber));
            var identifireProvider = await _identificationsUnitOfWork
                .ReadUntrackedEntities()
                .Where(i => i.ApplicationUserId == user.Id && i.ModelType == EntityType.Individual)
                .FirstOrDefaultAsync();
            if (identifireProvider is null)
                authClaims.Add(new Claim("VerifyProvider", "NULL"));
            else
            {
                var dueDiligenceRec = await _dueDiligenceVerificationQueuesUnitOfWork
                    .ReadUntrackedEntities()
                    .Where(d => d.IdentificationId == identifireProvider.Id && d.EntityType == EntityType.Individual)
                    .FirstOrDefaultAsync();
                var isProviderDataCompleted = await _identificationsUnitOfWork
               .IsRecordExistByExpressionAsync(i => i.ModelId == user.Id
               && i.ModelType == EntityType.Individual
               && i.SelfieImageId != null && i.IdentityImageId != null);
                if (dueDiligenceRec is not null)
                {
                    if (dueDiligenceRec.Status == Status.Pending)
                        authClaims.Add(new Claim("VerifyProvider", "Pending"));
                    if (dueDiligenceRec.Status == Status.Approved)
                        authClaims.Add(new Claim("VerifyProvider", "Approved"));
                    if (dueDiligenceRec.Status == Status.Denied)
                        authClaims.Add(new Claim("VerifyProvider", "Denied"));
                }
                else if (!isProviderDataCompleted)
                    authClaims.Add(new Claim("VerifyProvider", "InComplete"));
                else
                    authClaims.Add(new Claim("VerifyProvider", "NULL"));
            }

            var individualPracticeOwner = await _identificationsUnitOfWork
                .ReadUntrackedEntities()
                    .Where(i => i.ApplicationUserId == user.Id
                    && i.EntityId != null
                    && i.ModelType == EntityType.Individual)
                    .FirstOrDefaultAsync();
            if (individualPracticeOwner is not null)
                authClaims.Add(new Claim("IndividualPracticeOwner", "True"));
            else
                authClaims.Add(new Claim("IndividualPracticeOwner", "False"));
            if (entityId != Guid.Empty)
            {
                var isEntityUser = await _entityUsersUnitOfWork
                    .ReadUntrackedEntities()
                    .Where(eu => eu.ApplicationUserId == user.Id
                            && eu.EntityId == entityId && eu.IsEnabled == true && eu.IsCertified == true)
                    .FirstOrDefaultAsync();
                if (isEntityUser is not null)
                {
                    authClaims.Add(new Claim("EntityId", entityId.ToString(), ClaimValueTypes.String));
                    authClaims.Add(new Claim("EntityType", GetEntityType(entityId).Result.ToString(), ClaimValueTypes.String));
                    var isOwner = await _entityUsersUnitOfWork.GetSelectedColumnsByCondition(eu => eu.ApplicationUserId == user.Id && eu.EntityId == entityId
                    , eu => eu.IsOwner);
                    authClaims.Add(new Claim("IsOwner", isOwner.ToString(), ClaimValueTypes.String));
                    var identifire = await _identificationsUnitOfWork
                        .ReadUntrackedEntities()
                        .Where(i => i.EntityId == entityId)
                        .FirstOrDefaultAsync();
                    if (identifire is not null)
                        authClaims.Add(new Claim("IdentifireId", identifire.Id.ToString(), ClaimValueTypes.String));
                    var entityUserRole = await _dbContext.UserRoles
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(ur => ur.UserId == user.Id && ur.EntityId == entityId);
                    if (entityUserRole is not null)
                    {
                        var entityRole = await _roleManager.GetRoleNameAsync(await _roleManager.FindByIdAsync(entityUserRole.RoleId));
                        authClaims.Add(new Claim(ClaimTypes.Role, entityRole, ClaimValueTypes.String));
                    }
                    var isPracticeDataCompleted = await _identificationsUnitOfWork
                .IsRecordExistByExpressionAsync(i => i.EntityId == entityId
                && i.ModelType == EntityType.Individual
                && i.SelfieImageId != null && i.IdentityImageId != null);
                    var entityIdentification = await _identificationsUnitOfWork.GetSelectedColumnsByCondition(i => i.EntityId == entityId, i => i.Id);
                    var entityDueDiligenceRec = await _dueDiligenceVerificationQueuesUnitOfWork
                        .ReadUntrackedEntities()
                        .Where(d => d.IdentificationId == entityIdentification)
                        .FirstOrDefaultAsync();
                    if (entityDueDiligenceRec is not null)
                    {
                        if (entityDueDiligenceRec.Status == Status.Pending)
                            authClaims.Add(new Claim("IsEntityApproved", "Pending"));
                        if (entityDueDiligenceRec.Status == Status.Approved)
                            authClaims.Add(new Claim("IsEntityApproved", "Approved"));
                        if (entityDueDiligenceRec.Status == Status.Denied)
                            authClaims.Add(new Claim("IsEntityApproved", "Denied"));
                    }
                    else if (!isPracticeDataCompleted)
                        authClaims.Add(new Claim("IsEntityApproved", "InComplete"));
                    else
                        authClaims.Add(new Claim("IsEntityApproved", "NULL"));
                    var isHidden = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == entityId, e => e.IsHidden);
                    authClaims.Add(new Claim("IsHidden", isHidden.ToString()));
                    var isRendreringEnable = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == entityId, e => e.IsRenderingEnabled);
                    authClaims.Add(new Claim("IsRenderingEnabled", isRendreringEnable.ToString()));

                    var userTeamHasProvider = await _genericService.HasTeamsWithProvidersAsync(user.Id, entityId);
                    authClaims.Add(new Claim("UserTeamHasProvider", userTeamHasProvider));
                }
                var lastUserRecord = await _userJourneyService.GetLastRecord(entityId);
                if (lastUserRecord.IsT0)
                    authClaims.Add(new Claim("UserJurneyStatus", ((int)lastUserRecord.AsT0.ActionStatus).ToString()));
            }

            return authClaims;
        }

        public async Task<Response> InviteSystemAdmin(string email)
        {
            var currentUser = _currentUser.GetUserName();
            if (currentUser is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.Invalid);
            var invitation = new Invitations();
            var invitationresult = await _genericService
                .GetRecordExist(_invitationUnitOfWork, i => i.InvitedUserEmail == email && i.EntityId == Guid.Empty);
            if (invitationresult.IsT0)
            {
                invitation = invitationresult.AsT0;
                if (invitation.ApplicationUserId != null)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.AlreadySystemAdmin(email));
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.AlreadInvited(email));
            }
            else
            {
                var invitData = new InvitationsData();
                invitation = await CreateInvitation(Guid.Empty, currentUser, email);
            }
            await _emailService.InviteSystemAdmin(email, invitation.Id);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.InvitationSent);
        }

        public async Task<OneOf<Response, string>> UpdateSystemAdinInvitationStatus(Status invitationStatus, string email)
        {
            var invitationResult = await _genericService
                .GetRecordExist(_invitationUnitOfWork, i => i.InvitedUserEmail == email && i.EntityId == Guid.Empty);
            if (invitationResult.IsT1) return _genericService.GetExpiredLinkPage();

            var invitationRecord = invitationResult.AsT0;

            if (invitationRecord.Status == Status.Approved && invitationRecord.ApplicationUserId is not null || invitationRecord.Status == Status.Declined)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.YouAlreadyAppliedChangesToYourInvitation);

            if (invitationStatus == Status.Approved)
            {
                var user = await _userManager
                            .Users
                            .Where(u => u.Email == email && u.IsAdmin)
                            .SingleOrDefaultAsync();

                if (user is not null)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.AlreadyInSystem(email));
                invitationRecord.Status = Status.Approved;
                await _invitationUnitOfWork.UpdateAsync(invitationRecord);
                return await GetInvitedSystemAdminRegistrationLink(invitationRecord.Id);
            }
            else if (invitationStatus == Status.Declined)
            {
                invitationRecord.Status = Status.Declined;
                await _invitationUnitOfWork.UpdateAsync(invitationRecord);
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.UserDeclinedInvitation);
            }
            else
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.StatusShouldBeApprovedOrDeclined);
        }

        private async Task<Invitations> CreateInvitation(Guid entityId, string currentUser, string invitedUserEmail)
        {
            var invitation = new Invitations
            {
                Id = Guid.NewGuid(),
                EntityId = entityId,
                Status = Status.Pending,
                InvitationDate = DateTime.UtcNow,
                InvitedBy = currentUser,
                InvitedUserEmail = invitedUserEmail
            };
            return await _invitationUnitOfWork.CreateAsync(invitation);
        }

        private async Task<string> GetNotFoundLink()
        {
            return $"{Routes.NotFound(_webHostEnvironment)}";
        }

        private async Task<string> GetInvitedSystemAdminRegistrationLink(Guid invitationId)
        {
            return $"{Routes.SystemAdminRegistrationPage(_webHostEnvironment)}?I={invitationId}";
        }

        private async Task SetCustomUserProperties(RegisterDto dto, ApplicationUser user)
        {
            Random random = new Random();
            int randomNumber = random.Next(100000, 999999);
            user.UserName = $"{dto.FirstName.Trim().Replace(" ", "")}{dto.LastName.Trim().Replace(" ", "")}{randomNumber}";
            user.Id = Guid.NewGuid().ToString();
        }

        private async Task<OneOf<EntityUsers, Response>> CheckEntityUserExist(Guid entityId, string userId)
        {
            var entityUserRecord = await _entityUsersUnitOfWork
                    .ReadRecordByExpressionAsync(eu => eu.EntityId == entityId && eu.ApplicationUserId == userId
                            && eu.IsEnabled == true && eu.IsCertified == true);
            if (entityUserRecord is null)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            return entityUserRecord;
        }

        private string GenerateRefreshToken(int length)
        {
            var randomNumber = new Random();
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890abcdefghijklmnopqrstuvwxyz_";
            return new string(Enumerable.Repeat(chars, length).Select(s => s[randomNumber.Next(s.Length)]).ToArray());
        }

        public async Task AuditLogForRegister(ApplicationUser user, string entityId, bool isInvitation)
        {
            var userNameFormat = new NamingFormatter()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                NamingFormatterType = "FL"
            };
            var auditLog = await _dbContext.AuditLogs.Where(a => a.Values.Contains(user.Id)).FirstOrDefaultAsync();
            auditLog.UserId = user.Id;
            auditLog.Username = userNameFormat.ToString();
            auditLog.Action = isInvitation ? $"Register by Invitation for EntityId={Guid.Parse(_dataProtectorService.UnprotectData(entityId))}"
                : "Register";
            _dbContext.Update(auditLog);
            await _dbContext.SaveChangesAsync();
        }

        private async Task<ExternalAuthReadDto> ExtractUserInfoFromToken(HttpResponseMessage validationResult)
        {
            var payload = await validationResult.Content.ReadAsStringAsync();
            dynamic json = JsonConvert.DeserializeObject(payload);

            var name = json?.userPrincipalName ?? null;
            var mail = json?.mail ?? null;
            var key = json?.id ?? null;
            var fisrtName = json?.givenName ?? null;
            var surname = json?.surname ?? null;
            var mobilePhone = json?.mobilePhone ?? null;

            return new ExternalAuthReadDto { GivenName = fisrtName, FamilyName = surname, PhoneNumber = mobilePhone, UserName = name, Subject = key, Email = mail };
        }

        private async Task<bool> ValidateJwtTokenAndClientId(string idToken)
        {
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(idToken) as JwtSecurityToken;

            if (jsonToken == null)
                return false;

            var appId = jsonToken.Claims.FirstOrDefault(c => c.Type == "aud")?.Value;

            if (appId != _authentication.Microsoft.ClientId)
                return false;

            return true;
        }

        private async Task<ExternalAuthReadDto> VerifyGoogleToken(ExternalAuthDto externalAuth)
        {
            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings()
                {
                    Audience = new List<string>() { _authentication.Google.ClientId },
                    IssuedAtClockTolerance = TimeSpan.FromSeconds(120),
                    ExpirationTimeClockTolerance = TimeSpan.FromSeconds(120)
                };
                var payload = await GoogleJsonWebSignature.ValidateAsync(externalAuth.IdToken, settings);
                return payload.Adapt<ExternalAuthReadDto>();
            }
            catch (Exception e)
            {
                throw new GoogleIdTokenInvalidException(e.Message);
            }
        }

        private async Task<int> GetEntityType(Guid entityId)
        {
            var entityType = await _entityUnitOfWork
                .GetSelectedColumnsByCondition(e => e.Id == entityId, e => e.EntityType);
            return (int)entityType;
        }

        private async Task<bool> IsEntityApproved(Guid entityId)
        {
            var identfireId = await _identificationsUnitOfWork.GetSelectedColumnsByCondition(i => i.EntityId == entityId, i => i.Id);
            var dueDiligenceStatus = await _dueDiligenceVerificationQueuesUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == identfireId, i => i.Status);
            if (dueDiligenceStatus == Status.Approved)
                return true;
            return false;
        }

        public async Task<Response> SendPhoneNumberConfirmationCode(PhoneNumbersConfirmationDto dto)
        {
            var userExistsByPhoneNumber = await _genericService.CheckUserExistsByPhoneNumber(dto.PhoneNumber);
            if (userExistsByPhoneNumber is not null) return userExistsByPhoneNumber;
            var phoneRec = await _phoneNumbersConfirmationUnitOfWork
                .ReadRecordByExpressionAsync(p => p.PhoneNumber == dto.PhoneNumber);
            var formattedMessage = string.Empty;
            var smsData = new SmsData();
            if (phoneRec is not null)
            {
                if (DateTime.UtcNow < phoneRec.ResendConfirmationCodeDate)
                {
                    TimeSpan timeDifference = phoneRec.ResendConfirmationCodeDate - DateTime.UtcNow;
                    int remainingSeconds = timeDifference.Seconds;
                    if (phoneRec.ResendConfirmationCodeDate >= DateTime.UtcNow.AddSeconds(-10))
                        return await _genericService.CreateResponse(ResponseMessages.Error, string.Format(ResponseMessages.RetryAfterRemainSeconds, remainingSeconds));
                }
                var updatedConfirmationCode = _genericService.GenerateVerificationCode(6);
                phoneRec.PhoneNumberConfirmationCode = updatedConfirmationCode;
                phoneRec.ResendConfirmationCodeDate = DateTime.UtcNow.AddSeconds(10);
                phoneRec.CreatedAt = DateTime.UtcNow;
                phoneRec.IsVerified = false;
                await _phoneNumbersConfirmationUnitOfWork.UpdateAsync(phoneRec);
                var user = await _userManager.FindByIdAsync(_currentUser.GetUserId());
                user.PhoneNumber = dto.PhoneNumber;
                user.PhoneNumberConfirmed = false;
                await _userManager.UpdateAsync(user);

                formattedMessage = string.Format(ResponseMessages.ConfirmationPhoneNumber, updatedConfirmationCode);
                smsData = new SmsData
                {
                    ToPhoneNumber = dto.PhoneNumber,
                };
                var result = await _twilioSmsService.SendSms(smsData, formattedMessage, SmsReceiver.None);

                if (!result.IsT0 || result.AsT0.Status != ResponseMessages.Disabled)
                {
                    TransmissionStatus finalStatus;
                    string? sid = null;
                    string? errorMessage = null;

                    if (result.IsT0)
                    {
                        var response = result.AsT0;
                        finalStatus = TransmissionStatus.Failed;
                        errorMessage = response.Message;
                    }
                    else if (result.IsT1)
                    {
                        sid = result.AsT1;
                        finalStatus = TransmissionStatus.Sending;
                    }
                    else
                    {
                        finalStatus = TransmissionStatus.Failed;
                        errorMessage = "Unknown SMS result";
                    }
                    // 1. Load BAL Assembly
                    var balAssembly = Assembly.Load("MedExchange.BAL");

                    // 2. Load DTO Type
                    var dtoType = balAssembly.GetType("MedExchange.BAL.Domains.NotificationsAuditLog.Dtos.NotificationAuditLogForCreateDto");
                    if (dtoType == null)
                        throw new Exception("Type NotificationAuditLogForCreateDto not found");

                    // 3. Create instance of DTO
                    var dtoInstance = Activator.CreateInstance(dtoType);

                    // 4. Set DTO properties
                    dtoType.GetProperty("FromName")?.SetValue(dtoInstance, ResponseMessages.System);
                    dtoType.GetProperty("FromEmailOrPhoneNumber")?.SetValue(dtoInstance, _twilioSmsService.GetTwilioPhoneNumber());


                    dtoType.GetProperty("NotificationsType")?.SetValue(dtoInstance, NotificationsTypes.SMS);
                    dtoType.GetProperty("Status")?.SetValue(dtoInstance, finalStatus);
                    dtoType.GetProperty("MessageTitle")?.SetValue(dtoInstance, "Phone Number Confirmation");
                    dtoType.GetProperty("MessageContents")?.SetValue(dtoInstance, formattedMessage);
                    if (!string.IsNullOrEmpty(sid))
                        dtoType.GetProperty("TwilioSmsSid")?.SetValue(dtoInstance, sid);
                    // optional error message
                    dtoType.GetProperty("TransmissionError")?.SetValue(dtoInstance, errorMessage);

                    dtoType.GetProperty("ToType")?.SetValue(dtoInstance, ToType.User);

                    // 5. Prepare List<NotificationAuditLogRecipientEmailOrPhoneNumberDto>
                    var recipientType = balAssembly.GetType("MedExchange.BAL.Domains.NotificationsAuditLog.Dtos.NotificationAuditLogRecipientEmailOrPhoneNumberDto");
                    var recipientInstance = Activator.CreateInstance(recipientType);
                    recipientType.GetProperty("EmailOrPhoneNumber")?.SetValue(recipientInstance, dto.PhoneNumber);

                    var listType = typeof(List<>).MakeGenericType(recipientType);
                    var listInstance = Activator.CreateInstance(listType);
                    listType.GetMethod("Add")?.Invoke(listInstance, new[] { recipientInstance });

                    dtoType.GetProperty("ToEmailsOrPhoneNumber")?.SetValue(dtoInstance, listInstance);

                    // 6. Load concrete implementation of UnitOfWork
                    var uowConcreteType = balAssembly.GetType("MedExchange.BAL.Domains.NotificationsAuditLog.Contracts.UnitOfWorks.INotificationAuditLogUnitOfWork"); // concrete class not interface
                    if (uowConcreteType == null)
                        throw new Exception("NotificationAuditLogUnitOfWork not found");
                    var notificationAuditLogUOW = _serviceProvider.GetService(uowConcreteType);

                    // 7. Call LogNotificationAsync
                    var logMethod = uowConcreteType.GetMethod("LogNotificationAsync");
                    await (Task)logMethod.Invoke(notificationAuditLogUOW, new object[] { dtoInstance });

                }


                if (result.IsT0 && result.AsT0.Status == ResponseMessages.Error)
                    return result.AsT0;
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.ConfirmationPhoneNumberSent);
            }
            return await CreateAndSendConfirmationCode(dto);
        }

        private async Task<Response> CreateAndSendConfirmationCode(PhoneNumbersConfirmationDto dto)
        {
            var confirmationCode = _genericService.GenerateVerificationCode(6);
            var phoneNumberConfirmationRec = new PhoneNumbersConfirmation
            {
                PhoneNumber = dto.PhoneNumber,
                PhoneNumberConfirmationCode = confirmationCode,
                ResendConfirmationCodeDate = DateTime.UtcNow.AddSeconds(10),
            };

            await _phoneNumbersConfirmationUnitOfWork.CreateAsync(phoneNumberConfirmationRec);
            var formattedMessage = string.Format(ResponseMessages.ConfirmationPhoneNumber, confirmationCode);
            var smsData = new SmsData { ToPhoneNumber = dto.PhoneNumber };
            var result = await _twilioSmsService.SendSms(smsData, formattedMessage, SmsReceiver.None);

            if (!result.IsT0 || result.AsT0.Status != ResponseMessages.Disabled)
            {
                TransmissionStatus finalStatus;
                string? sid = null;
                string? errorMessage = null;

                if (result.IsT0)
                {
                    var response = result.AsT0;
                    finalStatus = TransmissionStatus.Failed;
                    errorMessage = response.Message;
                }
                else if (result.IsT1)
                {
                    sid = result.AsT1;
                    finalStatus = TransmissionStatus.Sending;
                }
                else
                {
                    finalStatus = TransmissionStatus.Failed;
                    errorMessage = "Unknown SMS result";
                }
                // 1. Load BAL Assembly
                var balAssembly = Assembly.Load("MedExchange.BAL");

                // 2. Load DTO Type
                var dtoType = balAssembly.GetType("MedExchange.BAL.Domains.NotificationsAuditLog.Dtos.NotificationAuditLogForCreateDto");
                if (dtoType == null)
                    throw new Exception("Type NotificationAuditLogForCreateDto not found");

                // 3. Create instance of DTO
                var dtoInstance = Activator.CreateInstance(dtoType);

                // 4. Set DTO properties
                dtoType.GetProperty("FromName")?.SetValue(dtoInstance, ResponseMessages.System);
                dtoType.GetProperty("FromEmailOrPhoneNumber")?.SetValue(dtoInstance, _twilioSmsService.GetTwilioPhoneNumber());


                dtoType.GetProperty("NotificationsType")?.SetValue(dtoInstance, NotificationsTypes.SMS);
                dtoType.GetProperty("Status")?.SetValue(dtoInstance, finalStatus);
                dtoType.GetProperty("MessageTitle")?.SetValue(dtoInstance, "Phone Number Confirmation");
                dtoType.GetProperty("MessageContents")?.SetValue(dtoInstance, formattedMessage);
                if (!string.IsNullOrEmpty(sid))
                    dtoType.GetProperty("TwilioSmsSid")?.SetValue(dtoInstance, sid);

                // optional error message
                dtoType.GetProperty("TransmissionError")?.SetValue(dtoInstance, errorMessage);

                dtoType.GetProperty("ToType")?.SetValue(dtoInstance, ToType.User);

                // 5. Prepare List<NotificationAuditLogRecipientEmailOrPhoneNumberDto>
                var recipientType = balAssembly.GetType("MedExchange.BAL.Domains.NotificationsAuditLog.Dtos.NotificationAuditLogRecipientEmailOrPhoneNumberDto");
                var recipientInstance = Activator.CreateInstance(recipientType);
                recipientType.GetProperty("EmailOrPhoneNumber")?.SetValue(recipientInstance, dto.PhoneNumber);

                var listType = typeof(List<>).MakeGenericType(recipientType);
                var listInstance = Activator.CreateInstance(listType);
                listType.GetMethod("Add")?.Invoke(listInstance, new[] { recipientInstance });

                dtoType.GetProperty("ToEmailsOrPhoneNumber")?.SetValue(dtoInstance, listInstance);

                // 6. Load concrete implementation of UnitOfWork
                var uowConcreteType = balAssembly.GetType("MedExchange.BAL.Domains.NotificationsAuditLog.Contracts.UnitOfWorks.INotificationAuditLogUnitOfWork"); // concrete class not interface
                if (uowConcreteType == null)
                    throw new Exception("NotificationAuditLogUnitOfWork not found");
                var notificationAuditLogUOW = _serviceProvider.GetService(uowConcreteType);

                // 7. Call LogNotificationAsync
                var logMethod = uowConcreteType.GetMethod("LogNotificationAsync");
                await (Task)logMethod.Invoke(notificationAuditLogUOW, new object[] { dtoInstance });
            }


            if (result.IsT0 && result.AsT0.Status == ResponseMessages.Error)
                return result.AsT0;

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.ConfirmationPhoneNumberSent);
        }

        public async Task<OneOf<ConfirmedPhoneNumberDto, Response>> VerifyPhoneNumber(VerifyPhoneNumbersDto dto)
        {
            var userExistsByPhoneNumber = await _genericService.CheckUserExistsByPhoneNumber(dto.PhoneNumber);
            if (userExistsByPhoneNumber is not null) return userExistsByPhoneNumber;
            var rec = await _phoneNumbersConfirmationUnitOfWork
                .ReadRecordByExpressionAsync(p => p.PhoneNumber == dto.PhoneNumber && p.PhoneNumberConfirmationCode == dto.ConfirmationCode);
            if (rec is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotVerifiedPhoneNumber);
            else if (rec.IsVerified)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.AlreadyVerifiedPhoneNumber);
            else if (DateTime.UtcNow - rec.CreatedAt <= TimeSpan.FromMinutes(2))
            {
                rec.IsVerified = true;
                await _phoneNumbersConfirmationUnitOfWork.UpdateAsync(rec);
                var user = await _userManager.FindByIdAsync(_currentUser.GetUserId());
                user.PhoneNumber = dto.PhoneNumber;
                user.PhoneNumberConfirmed = true;
                await _userManager.UpdateAsync(user);
                //create token and refresh
                var entityId = _currentUser.GetEntityId();
                AuthResponse token;
                if (!string.IsNullOrEmpty(entityId))
                {
                    token = await GenerateJwtToken(CreateTokenClaims, user, Guid.Parse(entityId), false, true, null, false);
                }
                else
                {
                    token = await GenerateJwtToken(CreateTokenClaims, user, Guid.Empty, false, true, null, false);
                }
                //check if there is no entity id

                return new ConfirmedPhoneNumberDto()
                {
                    Status = ResponseMessages.Success,
                    Message = ResponseMessages.VerifiedPhoneNumber,
                    Token = token.Token,
                    RefreshToken = token.RefreshToken,
                };
            }
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ExpiredVerificationCode);
        }

        private async Task<string> GetInviteStaffCompleteRegistrationLink(InvitationsData dto)
        {
            bool invitedProvider = false;
            if (dto.IsProvider is not null)
                invitedProvider = bool.Parse(_dataProtectorService.UnprotectData(dto.IsProvider));
            return invitedProvider ? $"{Routes.CompleteRegistrationPage(_webHostEnvironment)}?EId={dto.EntityId}&InvID={dto.InvitationId}&IP={dto.IsProvider}&SR={dto.StaffRole}&IDate={dto.InvitationDate}"
                : $"{Routes.CompleteRegistrationPage(_webHostEnvironment)}?EId={dto.EntityId}&InvID={dto.InvitationId}&SR={dto.StaffRole}&IDate={dto.InvitationDate}";
        }

        public async Task<Response> ChangePassword(ChangePasswordDto dto)
        {
            var userIdFromToken = _currentUser.GetUserId();
            var user = await _userManager
                .FindByIdAsync(userIdFromToken);
            if (user.PasswordHash is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.CannotForgotExternalUserPassword);
            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.FailedUpdatePassword);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.SuccessUpdatePassword);
        }

        public async Task ExpireAllRefreshTokens(string userId)
        {
            var allUserRefreshTokens = await _refreshTokenUnitOfWork
                   .ReadRecordsByExpressionAsync(r => r.ApplicationUserId == userId);
            foreach (var record in allUserRefreshTokens)
            {
                record.IsRevoked = true;
                record.IsUsed = true;
                record.ExpiresAt = DateTime.UtcNow.AddMinutes(-1);
            }
            await _refreshTokenUnitOfWork.UpdateRangeAsync(allUserRefreshTokens);
        }

        private async Task CreateRegisteredUserNotifications(string userId)
        {
            var getNotificationsPerUser = await _notificationsUnitOfWork
                .ReadRecordsByExpressionAsync(n => n.Type == NotificationType.PerUser);
            if (getNotificationsPerUser.Count > 0)
            {
                var userNotifications = new List<UserNotifications>();
                foreach (var notify in getNotificationsPerUser)
                {
                    var userNotification = new UserNotifications
                    {
                        ApplicationUserId = userId,
                        Notifications = notify,
                    };
                    userNotifications.Add(userNotification);
                }
                await _userNotificationsUnitOfWork
                    .AddRangeAsync(userNotifications);
            }
        }

        private async Task CreateUserNotificationsInPractice(Guid entityUserId)
        {
            var getUserNotificationsPerPractice = await _notificationsUnitOfWork
                .ReadRecordsByExpressionAsync(n => n.Type == NotificationType.PerUserInPractice);
            if (getUserNotificationsPerPractice.Count > 0)
            {
                var entityUserNotifications = new List<EntityUserNotifications>();
                foreach (var notify in getUserNotificationsPerPractice)
                {
                    var entityUserNotification = new EntityUserNotifications
                    {
                        EntityUserId = entityUserId,
                        Notifications = notify,
                    };
                    entityUserNotifications.Add(entityUserNotification);
                }
                await _entityUserNotificationsUnitOfWork
                    .AddRangeAsync(entityUserNotifications);
            }
        }

        private async Task CreateProviderNotificationsInPractice(Guid entityUserId)
        {
            var getProviderNotificationsPerPractice = await _notificationsUnitOfWork
                .ReadRecordsByExpressionAsync(n => n.Type == NotificationType.PerProviderInPractice);
            if (getProviderNotificationsPerPractice.Count > 0)
            {
                var entityUserNotifications = new List<EntityUserNotifications>();
                foreach (var notify in getProviderNotificationsPerPractice)
                {
                    var entityUserNotification = new EntityUserNotifications
                    {
                        EntityUserId = entityUserId,
                        Notifications = notify,
                    };
                    entityUserNotifications.Add(entityUserNotification);
                }
                await _entityUserNotificationsUnitOfWork
                    .AddRangeAsync(entityUserNotifications);
            }
        }

        private async Task CreateRegisteredSystemAdminNotifications(string userId)
        {
            var getNotificationsPerSystemAdmin = await _notificationsUnitOfWork
                .ReadRecordsByExpressionAsync(n => n.Type == NotificationType.PerSystemAdmin);
            if (getNotificationsPerSystemAdmin.Count > 0)
            {
                var userNotifications = new List<UserNotifications>();
                foreach (var notify in getNotificationsPerSystemAdmin)
                {
                    var userNotification = new UserNotifications
                    {
                        ApplicationUserId = userId,
                        Notifications = notify,
                        IsAdmin = true
                    };
                    userNotifications.Add(userNotification);
                }
                await _userNotificationsUnitOfWork
                    .AddRangeAsync(userNotifications);
            }
        }

        public async Task<string> RegenerateRegisterCode()
        {
            var generatedCode = await CreateUniqueCode();
            //store the code in the database
            var validCodes = await _registerationCode.ReadRecordsByExpressionAsync(r => r.IsUsed == false);
            if (validCodes.Count > 0)
            {
                foreach (var code in validCodes)
                {
                    code.IsUsed = true;
                    code.UpdatedAt = DateTime.UtcNow;
                    code.UpdatedAt = DateTime.UtcNow;
                }
                await _registerationCode.UpdateRangeAsync(validCodes);
            }
            var registrationCode = new RegisterationCode
            {
                Code = generatedCode,
                CreatedAt = DateTime.UtcNow
            };
            await _registerationCode.CreateAsync(registrationCode);
            return generatedCode;
        }

        public async Task<string> GetOrGenerateRegistrationCode()
        {
            var checkCode = await CheckRegistrationCodeExist();
            if (!checkCode.IsNullOrEmpty())
                return checkCode;
            return await RegenerateRegisterCode();
        }

        public async Task<Response> UpdateRegistrationCodeStatus(string code)
        {
            var registrationCode = await _registerationCode
                .ReadRecordByExpressionAsync(p => p.Code == code);
            if (registrationCode is null || registrationCode.IsUsed)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidRegistrationCode);
            try
            {
                registrationCode.IsUsed = true;
                registrationCode.UsedAt = DateTime.UtcNow;
                registrationCode.UpdatedAt = DateTime.UtcNow;
                var userId = _currentUser.GetUserId();
                registrationCode.UserId = userId;
                await _registerationCode.UpdateAsync(registrationCode);
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.SuccessToRegisterWithCode);
            }
            catch (Exception)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.FailedToRegisterWithCode);
            }
        }

        private async Task<string> CheckRegistrationCodeExist()
        {
            var code = await _registerationCode.ReadRecordByExpressionAsync(p => p.IsUsed == false);
            return code?.Code;
        }

        public async Task<string> CreateUniqueCode()
        {
            var random = new Random();
            var code = random.Next(100000, 999999).ToString();
            //check if the code is already exist
            var isExist = await _registerationCode
                .ReadRecordByExpressionAsync(p => p.Code == code);
            while (isExist is not null)
            {
                code = random.Next(100000, 999999).ToString();
                isExist = await _registerationCode
                    .ReadRecordByExpressionAsync(p => p.Code == code);
            }

            return code;
        }
    }
}