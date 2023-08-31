namespace MedExchange.Common.Concretes.Services.GenericService
{
    public class GenericService : IGenericService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUser _currentUser;
        private readonly IBaseUnitOfWork<Patients> _patientsUnitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _env;
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;
        private readonly IBaseUnitOfWork<GlobalInfo> _globalInfoUnitOfWork;
        private readonly IBaseUnitOfWork<TeamsEntityUsers> _teamsEntityUsersUnitOfWork;
        private readonly IBaseUnitOfWork<Teams> _teamsUnitOfWork;
        private readonly IBaseUnitOfWork<EntityUsers> _entityUsersUnitOfWork;

        public GenericService(
             UserManager<ApplicationUser> userManager, ICurrentUser currentUser,
             IWebHostEnvironment env, IBaseUnitOfWork<Patients> patientsUnitOfWork,
             IServiceProvider serviceProvider, IHttpContextAccessor httpContextAccessor,
             IConfiguration configuration, IBaseUnitOfWork<GlobalInfo> globalInfoUnitOfWork,
             IBaseUnitOfWork<TeamsEntityUsers> teamsEntityUsersUnitOfWork, IBaseUnitOfWork<Teams> teamsUnitOfWork,
             IBaseUnitOfWork<EntityUsers> entityUsersUnitOfWork)
        {
            _userManager = userManager;
            _currentUser = currentUser;
            _env = env;
            _patientsUnitOfWork = patientsUnitOfWork;
            _serviceProvider = serviceProvider;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _globalInfoUnitOfWork = globalInfoUnitOfWork;
            _teamsEntityUsersUnitOfWork = teamsEntityUsersUnitOfWork;
            _teamsUnitOfWork = teamsUnitOfWork;
            _entityUsersUnitOfWork = entityUsersUnitOfWork;
        }

        // Retrieves provider IDs accessible to the current user based on their team memberships.
        // Also indicates whether any of those teams do not have providers assigned.
        public async Task<(List<string> ProviderIds, bool HasTeamsWithoutProviders)> GetEntityUserTeamsProvidersIds()
        {
            // If the current user is an admin, they have full access to all providers
            if (_currentUser.GetUserEntityRole() == "Admin")
                return (null, false);

            var userId = _currentUser.GetUserId();
            var entityId = Guid.Parse(_currentUser.GetEntityId());

            // Get the current user's EntityUserId from their application user ID and entity
            var entityUserId = await _entityUsersUnitOfWork.GetSelectedColumnsByCondition(
                eu => eu.EntityId == entityId && eu.ApplicationUserId == userId,
                eu => eu.Id);

            // Get all the team IDs the user is part of
            var entityUserTeamsIds = await _teamsEntityUsersUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                teu => teu.EntityUserId == entityUserId,
                teu => teu.TeamId);

            // If the user is not assigned to any teams, they are granted full access
            if (!entityUserTeamsIds.Any())
                return (null, false);

            // Get provider IDs from each team the user is part of
            var teamsWithProviders = await _teamsUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                t => entityUserTeamsIds.Contains(t.Id),
                t => new
                {
                    TeamId = t.Id,
                    ProviderIds = t.TeamsEntityUsers
                                  .Where(teu => teu.EntityUsers.IsProvider)
                                  .Select(teu => teu.EntityUsers.ApplicationUserId)
                });

            // Flatten provider IDs and flag empty teams
            var providerIds = new HashSet<string>();
            var hasTeamsWithoutProviders = false;

            foreach (var team in teamsWithProviders)
            {
                if (team.ProviderIds.Any())
                    providerIds.UnionWith(team.ProviderIds);
                else
                    hasTeamsWithoutProviders = true;
            }

            return (providerIds.ToList(), hasTeamsWithoutProviders);
        }


        public async Task<string> HasTeamsWithProvidersAsync(string userId, Guid entityId)
        {
            // Admin has full access, so the flag is irrelevant
            if (_currentUser.GetUserEntityRole() == "Admin")
                return "true";

            // Get the EntityUserId of the current user
            var entityUserId = await _entityUsersUnitOfWork.GetSelectedColumnsByCondition(
              eu => eu.EntityId == entityId && eu.ApplicationUserId == userId,
              eu => eu.Id);

            // Fetch the teams associated with this EntityUser
            var entityUserTeamsIds = await _teamsEntityUsersUnitOfWork.GetSelectedColumnsByConditionToListAsync(
              teu => teu.EntityUserId == entityUserId,
              teu => teu.TeamId);

            // If no teams are associated, the flag is false
            if (!entityUserTeamsIds.Any())
                return "null";

            // Loop through the teams and check the ProviderExists property
            foreach (var teamId in entityUserTeamsIds)
            {
                var team = await _teamsUnitOfWork.ReadByIdAsync(teamId);
                if (team?.ProviderExists == true)
                {
                    return "true";
                }
            }

            // If no team has ProviderExists set to true, return "false"
            return "false";
        }

        public string FormatPhoneNumberToE164(string phoneNumber)
        {
            var digits = new string(phoneNumber.Where(char.IsDigit).ToArray());
            if (digits.Length == 10)
                return $"+1{digits}";
            return null;
        }

        public async Task<Response> CheckPhoneNumberStatusAsync(string smsPhoneNumber, SmsReceiver smsReceiver)
        {
            var userWithPhoneNumber = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == smsPhoneNumber);
            if (smsReceiver.HasFlag(SmsReceiver.User))
            {
                if (userWithPhoneNumber != null)
                {
                    if (!userWithPhoneNumber.PhoneNumberConfirmed)
                        return await CreateResponse(ResponseMessages.Error, ResponseMessages.NotConfirmedPhoneNumber);
                    if (!userWithPhoneNumber.TwilioOptedIn && !userWithPhoneNumber.ReceiveSmsMessages)
                        return await CreateResponse(ResponseMessages.Error, string.Format(ResponseMessages.UserIsOptedOut, "user"));
                }
            }
            if (smsReceiver.HasFlag(SmsReceiver.Patient))
            {
                var hash = await HashMd5Value(smsPhoneNumber);
                var patient = await _patientsUnitOfWork.ReadRecordByExpressionAsync(p => p.PhoneNumber == hash);

                if (patient != null && !patient.TwilioOptedIn)
                    return await CreateResponse(ResponseMessages.Error, string.Format(ResponseMessages.UserIsOptedOut, "patient"));
            }
            return null;
        }

        public async Task<Response> CheckUserExistsById(string id)
        {
            if (await _userManager.FindByIdAsync(id) is null)
                return await CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.User));
            return null;
        }

        public async Task<Response> CheckUserExistsByEmail(string email, bool isAdmin)
        {
            if (await _userManager
                    .Users
                    .Where(u => u.Email == email && u.IsAdmin == isAdmin)
                    .SingleOrDefaultAsync() is not null)
                return await CreateResponse(ResponseMessages.Error, ResponseMessages.Unique(ResponseMessages.Email));
            return null;
        }

        public async Task<ValidationResponse> ValidateDto<T>(T dto) where T : BaseDto
        {
            IValidator<T> validator = new BaseDtoValidator<T>();
            ValidationResult validationResult = await validator.ValidateAsync(dto);
            if (validationResult.IsValid) { }
            return new ValidationResponse { Errors = validationResult.Errors };
        }

        public async Task<Response> CreateResponse(string status, string message)
        {
            return new Response { Status = status, Message = message };
        }

        public async Task<OneOf<string, Response>> GetUserNameById(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null)
                return await CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.User));
            var userNameFormat = new NamingFormatter()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                NamingFormatterType = "FL"
            };
            var userName = userNameFormat.ToString();
            return userName;
        }

        public async Task<Response> CheckRecordExist<TEntity>(IBaseUnitOfWork<TEntity> unitOfWork, Expression<Func<TEntity, bool>> expression, string intended, bool isExist)
            where TEntity : BaseEntity
        {
            var isRecordExist = await unitOfWork.IsRecordExistByExpressionAsync(expression);
            if (!isRecordExist && isExist is false)
                return await CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(typeof(TEntity).Name));
            if ((isRecordExist && isExist is false) || (!isRecordExist && isExist is true)) { return null; }
            return await CreateResponse(ResponseMessages.Error, intended);
        }

        public async Task<OneOf<TEntity, Response>> GetRecordExist<TEntity>(IBaseUnitOfWork<TEntity> unitOfWork, Expression<Func<TEntity, bool>> expression)
            where TEntity : BaseEntity
        {
            var isRecordExist = await unitOfWork.IsRecordExistByExpressionAsync(expression);
            if (!isRecordExist)
                return await CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(typeof(TEntity).Name));
            var entity = await unitOfWork.ReadRecordByExpressionAsync(expression);
            return entity;
        }

        public async Task<OneOf<ApplicationUser, Response>> GetUserById(string id, bool isExist)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null && isExist is true)
                return await CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.User));
            return user;
        }

        public async Task<OneOf<ApplicationUser, Response>> GetUserByEmail(string email, bool isAdmin, bool isExist)
        {
            var user = await _userManager
                 .Users
                 .Where(u => u.Email == email && u.IsAdmin == isAdmin)
                 .SingleOrDefaultAsync();
            if (user is null && isExist is true)
                return await CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.User));
            return user;
        }

        public async Task<OneOf<List<TEntity>, Response>> RetrieveRecordsByExpressionAsync<TEntity>(IBaseUnitOfWork<TEntity> unitOfWork, Expression<Func<TEntity, bool>> expression, bool checkAssignedRecords, string? intended)
            where TEntity : BaseEntity
        {
            var result = await unitOfWork.ReadRecordsByExpressionAsync(expression);
            if (checkAssignedRecords && result.Count is not 0)
                return await CreateResponse(ResponseMessages.Error, intended);
            if (result is null)
                return await CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(typeof(TEntity).Name));
            return result;
        }

        public async Task<OneOf<TEntity, Response>> GetRecordExistTracked<TEntity>(IBaseUnitOfWork<TEntity> unitOfWork, Expression<Func<TEntity, bool>> expression) where TEntity : BaseEntity
        {
            var isRecordExist = await unitOfWork.IsRecordExistByExpressionAsync(expression);
            if (!isRecordExist)
                return await CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(typeof(TEntity).Name));
            var entity = await unitOfWork.ReadRecordByExpressionAsyncTracked(expression);
            return entity;
        }

        public string GenerateVerificationCode(int length)
        {
            var randomNumber = new Random();
            var chars = "0123456789";
            var code = new string(Enumerable.Repeat(chars, length)
                                .Select(s => s[randomNumber.Next(s.Length)]).ToArray());
            return code;
        }

        public async Task<Response> CheckImagesExtensions(IFormFile fileData)
        {
            if (fileData == null)
                return await CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidFile);

            string fileExtension = fileData.ContentType;
            var allowedExtensions = new[] {
              "image/png",
              "image/jpeg",
              "image/gif",
              "image/tiff",
              "application/dicom",
              "image/svg+xml"
            };

            if (!allowedExtensions.Contains(fileExtension))
                return await CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidExtension);

            return null;
        }

        public async Task<Response> CheckUserExistsByPhoneNumber(string phoneNumber)
        {
            if (await _userManager
                .Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber && u.Id != _currentUser.GetUserId()) is not null)
                return await CreateResponse(ResponseMessages.Error, ResponseMessages.Unique(ResponseMessages.PhoneNumber));
            return null;
        }

        public string GetExpiredLinkPage()
            => $"{Routes.ExpiredLink(_env)}";

        public async Task<bool> CompareInitialValueWithTableHashedValue(string initialValue)
        {
            string computedHash = await HashMd5Value(initialValue);
            //get the initial value from the table and hash it
            var hashedValue = await _patientsUnitOfWork.ReadRecordByExpressionAsync(b => b.PhoneNumber == computedHash);
            if (hashedValue == null)
            {
                return false;
            }
            return true;
        }

        public async Task<string> HashMd5Value(string value)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(value);
                byte[] hashBytes = await md5.ComputeHashAsync(new MemoryStream(bytes));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        public Task<OneOf<AuthResponse, Response>> ExecuteLogOutTask(RefreshTokenDto refreshTokenDto)
        {
            return Task.Run(async () =>
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
                    return await authService.LogOut(refreshTokenDto);
                }
            });
        }

        public bool CheckEnvironment()
        {
            return _configuration.GetValue<bool>("MigrationSettings:ApplyUpdateSystemAdminUser");
        }

        public int GetCaptureViaMobileSessionExpiration()
        {
            return _configuration.GetValue<int>("SystemGenericVariables:CaptureViaMobileSessionExpiration", 30);
        }

        public async Task<(string TechnicalSupportPhone, string SupportEmail)> GetTechnicalInfoForEmails()
        {
            var legalInfo = await _globalInfoUnitOfWork.ReadAsync();
            var technicalSupportPhone = legalInfo.FirstOrDefault()?.TechnicalSupportPhoneNumber;
            var supportEmail = legalInfo.FirstOrDefault()?.SupportEmail;

            return (technicalSupportPhone, supportEmail);
        }

        public async Task<List<T>> GetDtoAsATreeTask<T>(List<T> dto) where T : TreeableDto<T>, new()
        {
            if (dto == null || dto.Count == 0)
                return new List<T>();

            var dictionary = dto.ToDictionary(r => r.Key);
            var tree = new List<T>();

            foreach (var record in dto)
            {
                if (string.IsNullOrWhiteSpace(record.ParentId) || !dictionary.TryGetValue(record.ParentId, out var parent))
                {
                    tree.Add(record);
                }
                else
                {
                    parent.Children ??= new List<T>();

                    parent.Children.Add(record);
                }
            }

            return await Task.FromResult(tree);
        }

        public async Task<GlobalInfo> GetGlobalInfo()
        {
            try
            {
                var balAssembly = Assembly.Load("MedExchange.BAL");
                // Get the unit of work type
                var globalInfoUnitOfWorkType = balAssembly.GetType("MedExchange.BAL.Domains.GlobalInfos.Contracts.UnitOfWorks.IGlobalInfoUnitOfWork") ?? throw new Exception("Could not find IGlobalInfoUnitOfWork type");
                var unitOfWork = _serviceProvider.GetService(globalInfoUnitOfWorkType) ?? throw new Exception("Could not resolve IGlobalInfoUnitOfWork from service provider");
                // Get the method to invoke
                var globalInfoDetailsAsyncMethod = globalInfoUnitOfWorkType.GetMethod("GetGlobalInfoDetails") ?? throw new Exception("Could not find GetGlobalInfoDetails method");
                // Invoke the async method
                if (globalInfoDetailsAsyncMethod.Invoke(unitOfWork, null) is not Task invokeGlobalInfoDetailMethod)
                    throw new Exception("Method invocation did not return a Task");
                await invokeGlobalInfoDetailMethod.ConfigureAwait(false);
                var resultProperty = invokeGlobalInfoDetailMethod.GetType().GetProperty("Result");
                if (resultProperty == null)
                    throw new Exception("Could not access Result property of Task");
                return (GlobalInfo)resultProperty.GetValue(invokeGlobalInfoDetailMethod);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Reflection error: {ex.Message}");
                return null;
            }
        }
    }
}