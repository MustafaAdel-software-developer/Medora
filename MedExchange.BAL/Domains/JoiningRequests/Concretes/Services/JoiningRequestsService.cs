namespace MedExchange.BAL.Domains.JoiningRequest.Concretes.Services
{
    public class JoiningRequestsService : IJoiningRequestsService
    {
        private readonly IJoiningRequestsUnitOfWork _joiningRequestsUnitOfWork;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly ICurrentUser _currentUser;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _dbContext;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IEntityUserService _entityUserService;
        private readonly IInvitationUnitOfWork _invitationUnitOfWork;
        private readonly IEntityUserNotificationsService _entityUserNotificationsService;
        private readonly IUserNotificationsUnitOfWork _userNotificationsUnitOfWork;
        private readonly IIdentificationUnitOfWork _identificationUnitOfWork;

        public JoiningRequestsService(IJoiningRequestsUnitOfWork joiningRequestsUnitOfWork,
            IEntityUnitOfWork entityUnitOfWork, IEntityUserUnitOfWorks entityUserUnitOfWork, IGenericService genericService,
            ICurrentUser currentUser, RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager,
            ApplicationDbContext dbContext, IEmailService emailService, IWebHostEnvironment webHostEnvironment, 
            IEntityUserService entityUserService, IInvitationUnitOfWork invitationUnitOfWork, 
            IEntityUserNotificationsService entityUserNotificationsService, IUserNotificationsUnitOfWork userNotificationsUnitOfWork, 
            IIdentificationUnitOfWork identificationUnitOfWork)
        {
            _joiningRequestsUnitOfWork = joiningRequestsUnitOfWork;
            _entityUnitOfWork = entityUnitOfWork;
            _entityUserUnitOfWork = entityUserUnitOfWork;
            _genericService = genericService;
            _currentUser = currentUser;
            _roleManager = roleManager;
            _userManager = userManager;
            _dbContext = dbContext;
            _emailService = emailService;
            _webHostEnvironment = webHostEnvironment;
            _entityUserService = entityUserService;
            _invitationUnitOfWork = invitationUnitOfWork;
            _entityUserNotificationsService = entityUserNotificationsService;
            _userNotificationsUnitOfWork = userNotificationsUnitOfWork;
            _identificationUnitOfWork = identificationUnitOfWork;
        }

        public async Task<OneOf<JoiningRequestsForReadDto, Response>> AddJoiningRequests(JoiningRequestsForCreateDto dto)
        {
            if (dto.ApplicationUserId != _currentUser.GetUserId())
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var existingUser = await CheckExistingUser(dto.ApplicationUserId, dto.EntityId);
            if (existingUser is not null)
                return existingUser;

            var existingEntity = await CheckExistingEntity(dto.EntityId);
            if (existingEntity is not null)
                return existingEntity;

            var entityresult = await _genericService.GetRecordExist(_entityUnitOfWork, i => i.Id == dto.EntityId);
            if (entityresult.IsT1)
                return entityresult.AsT1;

            var existingRecordsForEntityIdAndUserId = await CheckExistingRecordsForEntityIdAndUserId(dto.ApplicationUserId, dto.EntityId);
            if (existingRecordsForEntityIdAndUserId is not null)
                return existingRecordsForEntityIdAndUserId;

            var mappedJoiningRequest = dto.Adapt<JoiningRequests>();
            var createdJoiningRequest = await _joiningRequestsUnitOfWork.CreateAsync(mappedJoiningRequest);
            var mappedJoinRequest = createdJoiningRequest.Adapt<JoiningRequestsForReadDto>();

            mappedJoinRequest.EntityName = entityresult.AsT0.Name;
            mappedJoinRequest.TechnicalSupportName = entityresult.AsT0.TechnicalSupportName;
            mappedJoinRequest.TechnicalSupportPhoneNumber = entityresult.AsT0.TechnicalSupportPhoneNumber;
            mappedJoinRequest.TechnicalSupportEmail = entityresult.AsT0.TechnicalSupportEmail;

            return mappedJoinRequest;
        }

        public async Task<OneOf<List<JoiningRequestsQueueReadDto>, Response>> GetJoiningRequestsByEntityIdAsync(Guid entityId)
        {
            var existingEntity = await CheckExistingEntity(entityId);
            if (existingEntity is not null)
                return existingEntity;
            var joinRequests = await _joiningRequestsUnitOfWork.GetJoiningRequestsByEntityIdAsync(entityId);
            var results = new List<JoiningRequestsQueueReadDto>();
            foreach (var joinRequest in joinRequests)
            {
                var isUserExist = await _entityUserUnitOfWork.IsRecordExistByExpressionAsync(eu => eu.EntityId == entityId && eu.ApplicationUser.Email == joinRequest.UserEmail);
                var joinResult = new JoiningRequestsQueueReadDto();
                results.Add(joinRequest.Adapt(joinResult));
                if (isUserExist)
                    results.Remove(joinRequest.Adapt(joinResult));
            }
            return results;
        }

        public async Task<OneOf<JoiningRequestsForReadDto, Response>> UpdateJoiningRequest(Guid id, JoiningRequestsForUpdateDto dto)
        {
            var entityIdSecurityCheck = await _joiningRequestsUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == id, i => i.EntityId);
            if (entityIdSecurityCheck != Guid.Parse(_currentUser.GetEntityId()))
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var currentUser = _currentUser.GetUserId();
            if (currentUser is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.AuthenticationRequired);
            var result = await _genericService.GetRecordExist(_joiningRequestsUnitOfWork, j => j.Id == id && !j.Entity.IsHidden && j.Status == Status.Pending);
            if (result.IsT1)
                return result.AsT1;

            var globalInfo = await _genericService.GetGlobalInfo();
            var MedExchangeCorporateAddress = globalInfo.MedExchangeCorporateAddress.ToString();

            var existingJoiningRequest = result.AsT0;
            if (dto.Status == Status.Approved)
            {
                existingJoiningRequest.IsApproved = true;
                existingJoiningRequest.IsEnabled = true;
                existingJoiningRequest.JoiningDate = DateTime.UtcNow;
                existingJoiningRequest.ApprovedBy = currentUser;
                existingJoiningRequest.Status = dto.Status;

                var updatedEntity = await _joiningRequestsUnitOfWork.UpdateAsync(existingJoiningRequest);
                var checkUserExist = await _entityUserUnitOfWork
                    .IsRecordExistByExpressionAsync(eu => eu.ApplicationUserId == existingJoiningRequest.ApplicationUserId && eu.EntityId == existingJoiningRequest.EntityId && eu.IsEnabled);
                if (checkUserExist)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UserJoined(ResponseMessages.User));
                var entityUser = new EntityUserForCreateDto
                {
                    IsApproved = true,
                    EntityId = existingJoiningRequest.EntityId,
                    ApplicationUserId = existingJoiningRequest.ApplicationUserId,
                };
                var mappedEntityUser = entityUser.Adapt<EntityUsers>();
                mappedEntityUser.LastCertifiedDate = DateTime.UtcNow;
                mappedEntityUser.IsCertified = true;
                mappedEntityUser.IsEnabled = true;
                mappedEntityUser.IsProvider = await _entityUserService.IsProvider(existingJoiningRequest.ApplicationUserId);
                await _entityUserUnitOfWork.CreateAsync(mappedEntityUser);

                var role = await _roleManager.FindByNameAsync(Enum.GetName(typeof(Roles), dto.Role));
                var userRole = new ApplicationUserRole()
                {
                    UserId = existingJoiningRequest.ApplicationUserId,
                    RoleId = role.Id,
                    EntityId = existingJoiningRequest.EntityId,
                    IsEnabled = true,
                    CreatedAt = DateTime.UtcNow,
                };
                await _dbContext.AddAsync(userRole);
                await _dbContext.SaveChangesAsync();
                var checkUserHasParactice = await _identificationUnitOfWork
                   .IsRecordExistByExpressionAsync(i => i.ApplicationUserId == existingJoiningRequest.ApplicationUserId
                   && i.ModelType == EntityType.Individual);
                if (checkUserHasParactice)
                {
                    await _entityUserNotificationsService
                    .CreateProviderNotificationsInPractice(mappedEntityUser.Id);
                }
                await _entityUserNotificationsService
                            .CreateUserNotificationsInPractice(mappedEntityUser.Id);
                var joinedUserEmail = await _userManager
                    .Users
                    .Where(u => u.Id == updatedEntity.ApplicationUserId)
                    .Select(u => u.Email)
                    .FirstOrDefaultAsync();
                var checkTheUserInInvitTable = await _invitationUnitOfWork
                    .GetSelectedColumnsByCondition(i => i.EntityId == updatedEntity.EntityId && i.InvitedUserEmail == joinedUserEmail
                    , i => i.Id);
                if (checkTheUserInInvitTable != Guid.Empty)
                    await _invitationUnitOfWork.DeleteAsync(checkTheUserInInvitTable);
                var isEmailEnabled =
                    await _userNotificationsUnitOfWork
                    .IsEmailEnabled(existingJoiningRequest.ApplicationUserId, NotificationReason.JoinRequestApproval);
                if (isEmailEnabled)
                {
                    var aprrovedUser = await _userManager.FindByIdAsync(existingJoiningRequest.ApplicationUserId);
                    var entity = await _entityUnitOfWork.ReadByIdAsync(existingJoiningRequest.EntityId);
                    var formattedEmailBody = string.Format(ResponseMessages.YourJoinRequestHasBeenApproved, entity.Name, Routes.LoginPage(_webHostEnvironment), MedExchangeCorporateAddress);
                    var message = new EmailSender(new string[] { aprrovedUser.Email! }, ResponseMessages.ApprovedJoinRequest, formattedEmailBody, nameof(ResponseMessages.YourJoinRequestHasBeenApproved));
                    var emailResult = await _emailService.SendEmail(message, ToType.User);
                }
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Approved(ResponseMessages.Request));
            }
            else if (dto.Status == Status.Denied)
            {
                existingJoiningRequest.IsApproved = false;
                existingJoiningRequest.DeniedBy = currentUser;
                existingJoiningRequest.Status = dto.Status;
                var updatedEntity = await _joiningRequestsUnitOfWork.UpdateAsync(existingJoiningRequest);
                var isEmailEnabled =
                    await _userNotificationsUnitOfWork
                    .IsEmailEnabled(existingJoiningRequest.ApplicationUserId, NotificationReason.JoinRequestDenial);
                if (isEmailEnabled)
                {
                    var declinedUser = await _userManager.FindByIdAsync(existingJoiningRequest.ApplicationUserId);
                    var entity = await _entityUnitOfWork.ReadByIdAsync(existingJoiningRequest.EntityId);
                    var formattedEmailBody = string.Format(ResponseMessages.YourJoinRequestHasBeenDeclined, entity.Name, MedExchangeCorporateAddress);
                    var message = new EmailSender(new string[] { declinedUser.Email! }, ResponseMessages.DeclinedJoinRequest, formattedEmailBody, nameof(ResponseMessages.YourJoinRequestHasBeenDeclined));
                    var emailResult = await _emailService.SendEmail(message, ToType.User);
                }
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Denied(ResponseMessages.Request));
            }
            else
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.StatusShouldBeApprovedOrDenied);
        }

        private async Task<Response> CheckExistingUser(string userId, Guid entityId)
        {
            var result = await _genericService.CheckUserExistsById(userId);
            if (result is not null)
                return result;
            var entityUser = await _entityUserUnitOfWork.IsUniqueIndexExist(entityId, userId);
            if (entityUser is not null && entityUser.IsOwner == true)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.YouCannotAskToJoinYourOwnEntity);
            else
                return null;
        }

        private async Task<Response> CheckExistingEntity(Guid entityId)
        {
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsHidden, null, false);
            return result;
        }

        private async Task<Response> CheckExistingRecordsForEntityIdAndUserId(string userId, Guid entityId)
        {
            var result = await _genericService.CheckRecordExist(_joiningRequestsUnitOfWork,
                j => j.ApplicationUserId == userId && j.EntityId == entityId,
                ResponseMessages.UserAlreadyMadeRequestForThisEntity, true);
            return result;
        }
    }
}