namespace MedExchange.DAL.Concretes.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGenericService _genericService;
        private CancellationToken cancellationToken = new CancellationToken();
        private readonly ApplicationDbContext _dbContext;
        private readonly ISieveProcessor _sieveProcessor;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IFileService _fileService;
        private readonly IAuthService _authService;
        private readonly IBaseUnitOfWork<Entity> _entityUnitOfWork;
        private readonly IDataProtectorService _dataProtectorService;
        private readonly IBaseUnitOfWork<Invitations> _invitationUnitOfWork;
        private readonly IBaseUnitOfWork<EntityUsers> _entityUsersUnitOfWork;
        private readonly IBaseUnitOfWork<Identifications> _identificationsUnitOfWork;
        private readonly IHubContext<NotificationHub, INotificationHubClient> _notify;
        private readonly ICurrentUser _currentUser;
        private readonly IBaseUnitOfWork<RefreshToken> _refreshTokenUnitOfWork;
        private readonly IServiceProvider _serviceProvider;
        private readonly IBaseUnitOfWork<EntityUserNotifications> _entityUserNotificationsUnitOfWork;
        private readonly IBaseUnitOfWork<UserNotifications> _userNotificationsUnitOfWork;
        private readonly IBaseUnitOfWork<Notifications> _notificationsUnitOfWork;
        private readonly IEmailService _emailService;
        private readonly ITwilioSmsService _twilioSmsService;
        private readonly ILogger<UserService> _logger;

        public UserService(UserManager<ApplicationUser> userManager, IGenericService genericService,
            ApplicationDbContext dbContext, ISieveProcessor sieveProcessor,
            RoleManager<ApplicationRole> roleManager, IFileService fileService,
            IBaseUnitOfWork<Entity> entityUnitOfWork, IAuthService authService, IDataProtectorService dataProtectorService,
            IBaseUnitOfWork<Invitations> invitationUnitOfWork, IBaseUnitOfWork<EntityUsers> entityUsersUnitOfWork,
            IBaseUnitOfWork<Identifications> identificationsUnitOfWork, ICurrentUser currentUser,
            IHubContext<NotificationHub, INotificationHubClient> notify, IBaseUnitOfWork<RefreshToken> refreshTokenUnitOfWork,
            IServiceProvider serviceProvider, IBaseUnitOfWork<EntityUserNotifications> entityUserNotificationsUnitOfWork,
            IBaseUnitOfWork<UserNotifications> userNotificationsUnitOfWork, IBaseUnitOfWork<Notifications> notificationsUnitOfWork,
            IEmailService emailService, ITwilioSmsService twilioSmsService, ILogger<UserService> logger)
        {
            _userManager = userManager;
            _genericService = genericService;
            _dbContext = dbContext;
            _sieveProcessor = sieveProcessor;
            _roleManager = roleManager;
            _fileService = fileService;
            _entityUnitOfWork = entityUnitOfWork;
            _authService = authService;
            _dataProtectorService = dataProtectorService;
            _invitationUnitOfWork = invitationUnitOfWork;
            _entityUsersUnitOfWork = entityUsersUnitOfWork;
            _identificationsUnitOfWork = identificationsUnitOfWork;
            _currentUser = currentUser;
            _notify = notify;
            _refreshTokenUnitOfWork = refreshTokenUnitOfWork;
            _serviceProvider = serviceProvider;
            _entityUserNotificationsUnitOfWork = entityUserNotificationsUnitOfWork;
            _userNotificationsUnitOfWork = userNotificationsUnitOfWork;
            _notificationsUnitOfWork = notificationsUnitOfWork;
            _emailService = emailService;
            _twilioSmsService = twilioSmsService;
            _logger = logger;
        }

        public async Task<OneOf<UserForReadDto, Response>> Edit(string userId, UserSettingsForUpdateDto dto)
        {
            await _genericService.ValidateDto(dto);

            // Check if phone number already exists
            var userExistsByPhoneNumber = await _genericService.CheckUserExistsByPhoneNumber(dto.PhoneNumber);
            if (userExistsByPhoneNumber is not null)
                return userExistsByPhoneNumber;

            // Fetch user by ID
            var result = await _genericService.GetUserById(userId, true);
            if (result.IsT1)
                return result.AsT1;

            var user = result.AsT0;

            // Check for duplicate email
            var duplicateEmailResponse = await CheckForDuplicateEmail(userId, dto.Email);
            if (duplicateEmailResponse.Status == ResponseMessages.Error)
                return duplicateEmailResponse;

            // Map basic fields
            await MapDtoToUserProperties(dto, user);

            // Handle new user image upload
            if (dto.UserImageFile?.FileDetails is not null)
            {
                var imageExtensionsResult = await _genericService.CheckImagesExtensions(dto.UserImageFile.FileDetails);
                if (imageExtensionsResult is not null)
                    return imageExtensionsResult;

                var userImage = await _fileService.UploadFileAsync(dto.UserImageFile, true);
                if (userImage.IsT1)
                    return userImage.AsT1;

                user.UserImage = userImage.AsT0.Id;
            }

            // Handle image removal
            if (dto.UserImageFile?.FileDetails is null && dto.UserImageFile?.FileType == 0 && user.UserImage is not null)
            {
                await _fileService.DeleteFileById((Guid)user.UserImage);
                user.UserImage = null;
            }

            // External users without passwords cannot change their email
            if (user.Email != dto.Email && user.PasswordHash is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.CannotChangeExternalUserEmail);

            // Update email
            var updateNewEmailResult = await UpdateUserEmailAsync(dto.Email, user);

            // Save updated user
            await _userManager.UpdateAsync(user);

            // If user has individual practice, update entity name
            var isUserHasIndiviualPractice = await _identificationsUnitOfWork
                .IsRecordExistByExpressionAsync(i =>
                    i.ApplicationUserId == userId &&
                    i.ModelType == EntityType.Individual &&
                    i.EntityId != null);

            if (isUserHasIndiviualPractice)
            {
                var entityId = await _identificationsUnitOfWork
                    .GetSelectedColumnsByCondition(i =>
                        i.ApplicationUserId == userId &&
                        i.ModelType == EntityType.Individual &&
                        i.EntityId != null, i => i.EntityId);

                using var scope = _serviceProvider.CreateScope();
                var entityUnitOfWork = scope.ServiceProvider.GetRequiredService<IBaseUnitOfWork<Entity>>();
                var userPractice = await entityUnitOfWork.ReadByIdAsync((Guid)entityId);

                if (userPractice is not null)
                {
                    var userNameFormat = new NamingFormatter
                    {
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        NamingFormatterType = "FL"
                    };
                    userPractice.Name = userNameFormat.ToString();
                    await entityUnitOfWork.UpdateAsync(userPractice);
                }
            }

            // Fetch updated user for return
            var userData = await GetUserById(user.Id);
            if (userData.IsT1)
                return userData.AsT1;

            userData.AsT0.IsNewEmail = updateNewEmailResult;
            return userData.AsT0;
        }


        public async Task<OneOf<UserForReadDto, Response>> EditUserPrivacy(string userId, UserPrivacyForUpdateDto privacyForUpdateDto)
        {
            await _genericService.ValidateDto(privacyForUpdateDto);
            var result = await _genericService.GetUserById(userId, true);
            if (result.IsT1) return result.AsT1;
            var user = result.AsT0;
            user.ReceiveSmsMessages = privacyForUpdateDto.ReceiveSmsMessages;
            await _userManager.UpdateAsync(user);
            await UpdateNotificationPreferences(user, privacyForUpdateDto.ReceiveSmsMessages);
            var userData = await GetUserById(user.Id);
            if (userData.IsT1)
                return userData.AsT1;
            return userData.AsT0;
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

        //get user privacy by user id
        public async Task<OneOf<UserPrivacyForReadDto, Response>> GetUserPrivacy(string userId)
        {
            var result = await _genericService.GetUserById(userId, true);
            if (result.IsT1) return result.AsT1;
            var user = result.AsT0;
            var userPrivacy = new UserPrivacyForReadDto
            {
                ReceiveSmsMessages = user.ReceiveSmsMessages
            };
            return userPrivacy;
        }

        public async Task<OneOf<AuthResponse, Response>> CompleteRegistrationForExternalProviders(string userId, UserSettingsForUpdateDto dto, InvitationsData? invitations)
        {
            await _genericService.ValidateDto(dto);
            var userExistsByPhoneNumber = await _genericService.CheckUserExistsByPhoneNumber(dto.PhoneNumber);
            if (userExistsByPhoneNumber is not null) return userExistsByPhoneNumber;
            var result = await _genericService.GetUserById(userId, true);
            if (result.IsT1) return result.AsT1;
            var user = result.AsT0;
            var duplicateEmailResponse = await CheckForDuplicateEmail(userId, dto.Email);
            if (duplicateEmailResponse.Status == ResponseMessages.Error)
                return duplicateEmailResponse;
            await MapDtoToUserProperties(dto, user);
            var updateNewEmailResult = await UpdateUserEmailAsync(dto.Email, user);
            var isEntityExist = false;
            var isInvitationExist = false;
            var invitation = new Invitations();
            if (invitations.EntityId != null)
            {
                var entityIsExists = await _genericService.GetRecordExist(_entityUnitOfWork, e => e.Id == Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId)));
                if (entityIsExists.IsT0)
                {
                    isEntityExist = true;
                    var invitedProvider = false;
                    if (invitations.IsProvider is not null)
                        invitedProvider = bool.Parse(_dataProtectorService.UnprotectData(invitations.IsProvider));
                    var invitationResult = invitedProvider ?
                        await _genericService.GetRecordExist(_invitationUnitOfWork,
                        i => i.EntityId == Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId))
                        && i.InvitedUserEmail == dto.Email &&
                        i.InvitationDate == DateTime.Parse(_dataProtectorService.UnprotectData(invitations.InvitationDate.ToString()))
                        && i.IsProvider == invitedProvider
                        && i.StaffRole == (Roles)Enum.Parse(typeof(Roles), _dataProtectorService.UnprotectData(invitations.StaffRole.ToString())))

                        : await _genericService.GetRecordExist(_invitationUnitOfWork,
                        i => i.EntityId == Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId))
                         && i.InvitedUserEmail == dto.Email &&
                        i.InvitationDate == DateTime.Parse(_dataProtectorService.UnprotectData(invitations.InvitationDate.ToString()))
                        && i.StaffRole == (Roles)Enum.Parse(typeof(Roles), _dataProtectorService.UnprotectData(invitations.StaffRole.ToString())));
                    if (invitationResult.IsT1)
                        return invitationResult.AsT1;
                    invitation = invitationResult.AsT0;
                    if (invitation is not null)
                        isInvitationExist = true;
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
            isEntityExist = await _entityUsersUnitOfWork.IsRecordExistByExpressionAsync(eu => eu.ApplicationUserId == userId);
            var entityId = invitations.EntityId != null ? Guid.Parse(_dataProtectorService.UnprotectData(invitations.EntityId)) : Guid.Empty;
            var token = await _authService.GenerateJwtToken(_authService.CreateTokenClaims, user, entityId, false, true, null, false);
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
                IsCompletedRegister = true,
                EntityExist = isEntityExist,
                InvittionExist = isInvitationExist,
                Token = token.Token,
                AccessTokenExpiresAt = token.AccessTokenExpiresAt,
                RefreshToken = token.RefreshToken,
                RefreshTokenExpiresAt = token.RefreshTokenExpiresAt,
                IsInvitedAsAProvider = invitation.IsProvider
            };
        }

        public async Task<List<UserForReadDto>> GetAllUsers()
        {
            return _userManager.Users.ToListAsync(cancellationToken).Result.Adapt<List<UserForReadDto>>();
        }

        // Retrieves a user by their ID, maps them to a DTO, and loads their profile image if available
        public async Task<OneOf<UserForReadDto, Response>> GetUserById(string userId)
        {
            // Attempt to fetch the user using a generic service
            var result = await _genericService.GetUserById(userId, true);

            // If the result is a failure (T1), return the error
            if (result.IsT1) return result.AsT1;

            var user = result.AsT0;

            // Adapt the user entity to a DTO
            var userDto = user.Adapt<UserForReadDto>();

            // If the user has an image ID, fetch the image file
            if (user.UserImage is not null)
            {
                var imageResult = await _fileService.GetFileAsync((Guid)user.UserImage);

                // If the image fetch failed, return the error
                if (imageResult.IsT1)
                    return imageResult.AsT1;

                userDto.UserImage = imageResult.AsT0;
            }

            return userDto;
        }

        // Fetches a list of users by their IDs and maps them to UserForReadDto
        public async Task<List<UserForReadDto>> GetUsersByIds(IEnumerable<string> userIds)
        {
            var users = await _userManager.Users
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();

            var result = new List<UserForReadDto>();

            foreach (var user in users)
            {
                var dto = user.Adapt<UserForReadDto>();

                if (user.UserImage != null)
                {
                    var imageResult = await _fileService.GetFileAsync(user.UserImage.Value);
                    if (imageResult.IsT0)
                        dto.UserImage = imageResult.AsT0;
                }

                result.Add(dto);
            }

            return result;
        }

        public async Task<Response> DeleteSystemAdmin(string userId)
        {
            var result = await _genericService.GetUserById(userId, true);
            if (result.IsT1) return result.AsT1;
            var currentUserId = _currentUser.GetUserId();
            if (userId == currentUserId)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ActionOnYourself);
            var userEmail = await _userManager
                .Users
                .Where(u => u.Id == userId)
                .Select(u => u.Email)
                .FirstOrDefaultAsync();

            var invitation = await _invitationUnitOfWork
                .ReadRecordByExpressionAsync(i => i.InvitedUserEmail == userEmail && i.EntityId == Guid.Empty);
            if (invitation is not null)
                await _invitationUnitOfWork.DeleteAsync(invitation.Id);
            var user = result.AsT0;
            user.IsDeleted = true;
            user.DeletedAt = DateTime.UtcNow;
            user.ExpiresAllTokensIssuedBefore = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
            await _userManager.RemoveFromRoleAsync(user, "SystemAdministrator");
            await _authService.ExpireAllRefreshTokens(userId);
            var notification = new UserTrackingNotification
            {
                NotifyTo = userId,
                Action = Constants.LogOut
            };
            if (user.ConnectionId is not null)
                await _notify.Clients.Client(user.ConnectionId).NotifyUserTracking(notification);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Deleted(ResponseMessages.Admin));
        }

        private async Task MapDtoToUserProperties(UserSettingsForUpdateDto dto, ApplicationUser user)
        {
            user.FirstName = dto.FirstName;
            user.MiddleName = dto.MiddleName;
            user.LastName = dto.LastName;
            user.Suffix = dto.Suffix;
            user.PhoneNumber = dto.PhoneNumber;
            user.DateOfBirth = dto.DateOfBirth;
            user.Gender = dto.Gender;
            user.UpdatedAt = DateTime.UtcNow;
            if (dto.ReceiveSmsMessages != null) user.ReceiveSmsMessages = (bool)dto.ReceiveSmsMessages;
        }

        private async Task<bool> UpdateUserEmailAsync(string newEmail, ApplicationUser user)
        {
            bool isNewEmail;
            if (newEmail != user.Email)
            {
                isNewEmail = true;
                user.Email = newEmail;
                user.EmailConfirmed = false;
                user.ExpiresAllTokensIssuedBefore = DateTime.UtcNow;
            }
            else
                isNewEmail = false;
            return isNewEmail;
        }

        private async Task<Response> CheckForDuplicateEmail(string userId, string email)
        {
            var result = await _genericService.GetUserByEmail(email, false, false);
            if (result.IsT1) return result.AsT1;
            var userWithEmailAlreadyExists = result.AsT0;
            if (userWithEmailAlreadyExists is not null && userWithEmailAlreadyExists.Id != userId)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.EmailAlreadyAssigned);

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Success);
        }

        public async Task<OneOf<List<UserRolesForReadDto>, Response>> GetUserRoles(Guid entityId, string userId)
        {
            var entityExist = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId, null, false);
            if (entityExist is not null)
                return entityExist;
            var userExist = await _genericService.CheckUserExistsById(userId);
            if (userExist is not null)
                return userExist;

            var userRoles = _dbContext.UserRoles
                .AsNoTracking()
                .Where(ur => ur.EntityId == entityId && ur.UserId == userId)
                .Select(ur => new UserRolesForReadDto
                {
                    EntityId = ur.EntityId,
                    UserId = ur.UserId,
                    RoleId = ur.RoleId,
                    IsEnabled = ur.IsEnabled
                });
            var result = userRoles.ToList();
            result.ForEach(r =>
            {
                r.Role = GetRoleName(r.RoleId);
            });
            return result;
        }

        private string GetRoleName(string roleId)
        {
            var role = _roleManager.FindByIdAsync(roleId).Result;
            return role.Name;
        }

        public async Task<string> GetUserEmail(string userId)
        => await _userManager.Users.Where(u => u.Id == userId)
                .Select(u => u.Email)
                .FirstOrDefaultAsync();

        public async Task<string> GetUserName(string userId)
        {
            var user = await _userManager.Users
                .Where(u => u.Id == userId)
                .Select(u => new
                {
                    FirstName = u.FirstName,
                    LastName = u.LastName
                })
                .FirstOrDefaultAsync();
            var userNameFormat = new NamingFormatter()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                NamingFormatterType = "FL"
            };
            return userNameFormat.ToString();
        }

        // Fetches the profile image URL of a user by their ID, if it exists
        public async Task<string> GetUserImage(string userId)
        {
            // Look up the user in the identity store
            var user = await _userManager.FindByIdAsync(userId);

            // If the user and their image ID exist, try to fetch the image file
            if (user?.UserImage != null)
            {
                var userImageResult = await _fileService.GetFileAsync((Guid)user.UserImage);

                // If the image fetch succeeded, return the image URL/path
                if (userImageResult.IsT0)
                    return userImageResult.AsT0;
            }

            // Return an empty string if no image was found
            return string.Empty;
        }


        public async Task<List<string>> GetSystemAdminsEmails()
        => await _userManager
            .Users
            .Where(u => u.IsAdmin == true)
            .Select(u => u.Email)
            .ToListAsync();

        public async Task<string> GetUserConnectionId(string userId)
        => await _userManager
            .Users.
            Where(u => u.Id == userId)
            .Select(u => u.ConnectionId)
            .FirstOrDefaultAsync();

        public async Task<List<AdminsUsersForReadDto>> GetAllAdmins()
        {
            return await _userManager
               .Users
               .Where(u => u.IsAdmin)
               .Select(u => new AdminsUsersForReadDto
               {
                   Id = u.Id,
                   Email = u.Email,
                   UserName = new NamingFormatter()
                   {
                       FirstName = u.FirstName,
                       LastName = u.LastName,
                       NamingFormatterType = "FL"
                   }.ToString(),
                   IsEnabled = u.IsEnabled,
               })
               .ToListAsync();
        }

        //methode to check user password
        public async Task<Response> CheckUserPassword(UserPasswordForCheckDto passwordForCheckDto)
        {
            var user = await _userManager.FindByIdAsync(passwordForCheckDto.UserId);
            if (user is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserNotFound);
            var result = await _userManager.CheckPasswordAsync(user, passwordForCheckDto.Password);
            if (!result)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.PasswordIncorrect);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Success);
        }

        public async Task<OneOf<Response, UserPinCodeTokenForCreateDto>> SetUserPinCode(UserPinCodeForCreateDto pinCodeForCreateDto)
        {
            // Check if user exists
            var userId = _currentUser.GetUserId();
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserNotFound);
            var checkRefrshTokenExistsForUser = await _refreshTokenUnitOfWork
                .IsRecordExistByExpressionAsync(r => r.ApplicationUserId == userId && r.Token == pinCodeForCreateDto.RefreshToken);
            if (!checkRefrshTokenExistsForUser)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidRefreshToken);
            var checkUserIsProvider = await _identificationsUnitOfWork
                .IsRecordExistByExpressionAsync(i => i.ApplicationUserId == userId && i.ModelType == EntityType.Individual);
            if (!checkUserIsProvider)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotProvider);
            user.PinCode = new PasswordHasher<ApplicationUser>()
                .HashPassword(null, pinCodeForCreateDto.PinCode);
            user.ExpiresAllTokensIssuedBefore = DateTime.UtcNow;
            //save changes
            await _userManager.UpdateAsync(user);
            //expire user token
            var refreshTokenDto = new RefreshTokenDto()
            {
                RefreshToken = pinCodeForCreateDto.RefreshToken
            };
            //get user entity id
            var entityId = _currentUser.GetEntityId();
            //parse entity id to guid
            var entityIdGuid = Guid.Parse(entityId);
            //expire user token
            await _authService.LogOut(refreshTokenDto);
            //generate new token
            await Task.Delay(5000, cancellationToken);
            var token = await _authService.GenerateJwtToken(_authService.CreateTokenClaims, user, entityIdGuid, false, true, null, false);
            //return auth response

            return new UserPinCodeTokenForCreateDto()
            {
                Message = ResponseMessages.PinCodeCreated,
                Token = token.Token,
                RefreshToken = token.RefreshToken
            };
        }

        public async Task<Response> EnableOrDisableSystemAdmin(string userId, AdminUsersForUpdateDto dto)
        {
            var result = await _genericService.GetUserById(userId, true);
            if (result.IsT1) return result.AsT1;
            var currentUserId = _currentUser.GetUserId();
            if (userId == currentUserId)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ActionOnYourself);
            var user = result.AsT0;
            user.IsEnabled = dto.IsEnabled;
            user.ExpiresAllTokensIssuedBefore = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
            if (!dto.IsEnabled)
            {
                await _authService.ExpireAllRefreshTokens(userId);
                var notification = new UserTrackingNotification
                {
                    NotifyTo = userId,
                    Action = Constants.LogOut
                };
                if (user.ConnectionId is not null)
                    await _notify.Clients.Client(user.ConnectionId).NotifyUserTracking(notification);
            }
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Admin));
        }

        public async Task<Roles?> GetEntityUserRole(Guid entityId, string userId)
        {
            var roleId = await _dbContext.UserRoles
                .Where(ur => ur.UserId == userId && ur.EntityId == entityId)
                .Select(ur => ur.RoleId)
                .FirstOrDefaultAsync();

            if (roleId == null)
                return null;

            var userRole = await _roleManager.FindByIdAsync(roleId);

            return userRole != null
                ? Enum.TryParse<Roles>(userRole.Name, out var role) ? role : null
                : null;
        }

        public async Task<Dictionary<string, Roles?>> GetEntityUserRoles(Guid entityId, List<string> userIds)
        {
            // Fetch role IDs for the given users within the specified entity
            var userRoleIds = await _dbContext.UserRoles
                .Where(ur => ur.EntityId == entityId && userIds.Contains(ur.UserId))
                .Select(ur => new { ur.UserId, ur.RoleId })
                .ToListAsync();

            // Initialize result dictionary with null values
            var userRoles = userIds.ToDictionary(userId => userId, _ => (Roles?)null);

            if (!userRoleIds.Any())
                return userRoles;

            // Fetch all roles in a single query
            var roleIds = userRoleIds.Select(ur => ur.RoleId).Distinct().ToList();
            var roles = await _roleManager.Roles
                .Where(r => roleIds.Contains(r.Id))
                .ToDictionaryAsync(r => r.Id, r => r.Name);

            // Map roles to users (one role per user)
            foreach (var ur in userRoleIds)
            {
                if (roles.TryGetValue(ur.RoleId, out var roleName) && Enum.TryParse<Roles>(roleName, out var role))
                {
                    userRoles[ur.UserId] = role;
                }
            }

            return userRoles;
        }

        public async Task<Response> TestUserSMSNotification()
        {
            var currentUserId = _currentUser.GetUserId();
            var user = await _userManager.FindByIdAsync(currentUserId);
            if (user is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserNotFound);

            var checkTwilio = await _twilioSmsService.CheckTwilioServiceStatus();
            if (checkTwilio.Status != "true")
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SMSNotificationsTurnedOff);

            if (!user.PhoneNumberConfirmed)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotConfirmedPhoneNumber);

            if (!(user.ReceiveSmsMessages && user.TwilioOptedIn))
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotSubscribedToReceiveSMS);

            var smsData = new SmsData
            {
                ToPhoneNumber = user.PhoneNumber,
            };

            var result = await _twilioSmsService.SendSms(smsData, ResponseMessages.TestSMSMessage, SmsReceiver.User);

            if(!result.IsT0 || result.AsT0.Status != ResponseMessages.Disabled)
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
                dtoType.GetProperty("MessageTitle")?.SetValue(dtoInstance, "Test SMS");
                dtoType.GetProperty("MessageContents")?.SetValue(dtoInstance, ResponseMessages.TestSMSMessage);
                
                if (!string.IsNullOrEmpty(sid))
                    dtoType.GetProperty("TwilioSmsSid")?.SetValue(dtoInstance, sid);
                // optional error message
                dtoType.GetProperty("TransmissionError")?.SetValue(dtoInstance, errorMessage);

                dtoType.GetProperty("ToType")?.SetValue(dtoInstance, ToType.User);

                // 5. Prepare List<NotificationAuditLogRecipientEmailOrPhoneNumberDto>
                var recipientType = balAssembly.GetType("MedExchange.BAL.Domains.NotificationsAuditLog.Dtos.NotificationAuditLogRecipientEmailOrPhoneNumberDto");
                var recipientInstance = Activator.CreateInstance(recipientType);
                recipientType.GetProperty("EmailOrPhoneNumber")?.SetValue(recipientInstance, smsData.ToPhoneNumber);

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

            var formattedResponse = string.Format(ResponseMessages.TestSMSSent, user.PhoneNumber);

            return await _genericService.CreateResponse(ResponseMessages.Success, formattedResponse);
        }

        public async Task<Response> TestUserEmailNotification()
        {
            var currentUserId = _currentUser.GetUserId();
            var user = await _userManager.FindByIdAsync(currentUserId);
            if (user is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserNotFound);

            if (user.EmailConfirmed)
            {
                var legalInfo = await _genericService.GetGlobalInfo();
                var technicalSupportPhone = legalInfo.TechnicalSupportPhoneNumber;
                var supportEmail = legalInfo.SupportEmail;
                var noticeEmail = legalInfo.PracticeNoticeEmail;
                string MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

                var formattedEmailBody = string.Format(ResponseMessages.TestEmailBody, user.FirstName, technicalSupportPhone, supportEmail, MedExchangeCorporateAddress);
                var message = new EmailSender(
                    new[] { user.Email },
                    ResponseMessages.TestEmailSubject,
                    formattedEmailBody,
                    nameof(ResponseMessages.TestEmailBody)
                );

                var mailSent = await _emailService.SendEmail(message, ToType.User);

                if (!mailSent)
                {
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ErrorAtMailService);
                }

                var formattedResponse = string.Format(ResponseMessages.TestEmailSent, user.Email, noticeEmail ?? supportEmail);
                return await _genericService.CreateResponse(ResponseMessages.Success, formattedResponse);
            }

            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.YourEmailIsNotConfirmed);
        }

        public async Task<Response> HandleSmsDeliveryCallbackAsync(string messageSid, string messageStatus)
        {
            _logger.LogInformation($"[Twilio Callback] Sid: {messageSid}, Status: {messageStatus}");

            var status = messageStatus.ToLower() switch
            {
                "queued" or "sending" => TransmissionStatus.Sending,
                "sent" or "undelivered" or "receiving" => TransmissionStatus.Sent,
                "delivered" or "received" or "accepted" or "read" or "scheduled" or "partially_delivered" => TransmissionStatus.Delivered,
                "failed" or "canceled" => TransmissionStatus.Failed,
                _ => TransmissionStatus.Sending
            };

            try
            {
                // Load BAL Assembly
                var balAssembly = Assembly.Load("MedExchange.BAL");

                // Get concrete UoW class
                var uowType = balAssembly.GetType("MedExchange.BAL.Domains.NotificationsAuditLog.Contracts.UnitOfWorks.INotificationAuditLogUnitOfWork");
                if (uowType == null)
                    return new Response { Status = ResponseMessages.Error, Message = "UoW type not found" };

                // Resolve instance from DI
                var uowInstance = _serviceProvider.GetService(uowType);
                if (uowInstance == null)
                    return new Response { Status = ResponseMessages.Error, Message = "Failed to resolve UoW from DI" };


                var concreteType = uowInstance.GetType();

                // Get method: GetByTwilioSmsSidAsync
                var getLogMethod = concreteType.GetMethod("GetByTwilioSmsSidAsync");
                if (getLogMethod == null)
                    return new Response { Status = ResponseMessages.Error, Message = "Get method not found" };

                // Call the method
                var getTask = (Task)getLogMethod.Invoke(uowInstance, new object[] { messageSid });
                await getTask.ConfigureAwait(false);
                var resultProperty = getTask.GetType().GetProperty("Result");
                var logInstance = resultProperty?.GetValue(getTask);

                if (logInstance == null)
                    return new Response { Status = ResponseMessages.MsgNotFound };

                // Set updated status
                var logType = logInstance.GetType();
                logType.GetProperty("Status")?.SetValue(logInstance, status);

                // UpdateAsync
                var updateMethod = concreteType.GetMethod("UpdateAsync");
                if (updateMethod == null)
                    return new Response { Status = ResponseMessages.Error, Message = "UpdateAsync not found" };
                var updateTask = (Task)updateMethod.Invoke(uowInstance, new object[] { logInstance });
                await updateTask.ConfigureAwait(false);

                // SaveChanges
                var saveMethod = concreteType.GetMethod("SaveChanges");
                if (saveMethod == null)
                    return new Response { Status = ResponseMessages.Error, Message = "SaveChanges not found" };
                var saveTask = (Task)saveMethod.Invoke(uowInstance, null);
                await saveTask.ConfigureAwait(false);

                return new Response { Status = ResponseMessages.Success };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while handling Twilio Callback via Reflection.");
                return new Response { Status = ResponseMessages.Error, Message = ex.Message };
            }
        }
    }
}