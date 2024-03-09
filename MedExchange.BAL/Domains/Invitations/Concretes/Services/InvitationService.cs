namespace MedExchange.BAL.Domains.Invitation.Concretes.Services;
public class InvitationService : IInvitationService
{
    private readonly IInvitationUnitOfWork _invitationUnitOfWork;
    private readonly IBaseUnitOfWork<EntityUsers> _entityUsersUnitOfWork;
    private readonly IEntityUnitOfWork _entityUnitOfWork;
    private readonly ApplicationDbContext _dbContext;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuthService _authService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IGenericService _genericService;

    public InvitationService(IInvitationUnitOfWork invitationUnitOfWork, IBaseUnitOfWork<EntityUsers> entityUsersUnitOfWork,
        ApplicationDbContext dbContext, RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager,
        IAuthService authService, IHttpContextAccessor httpContextAccessor, IGenericService genericService,
        IEntityUnitOfWork entityUnitOfWork)
    {
        _invitationUnitOfWork = invitationUnitOfWork;
        _entityUsersUnitOfWork = entityUsersUnitOfWork;
        _dbContext = dbContext;
        _roleManager = roleManager;
        _userManager = userManager;
        _authService = authService;
        _httpContextAccessor = httpContextAccessor;
        _genericService = genericService;
        _entityUnitOfWork = entityUnitOfWork;
    }

    public async Task<OneOf<InvitationsForReadDto, Response>> GetInvitationData(Guid invitationId)
    {
        var result = await _genericService.GetRecordExist(_invitationUnitOfWork, e => e.Id == invitationId);
        if (result.IsT1)
            return result.AsT1;
        return result.AsT0.Adapt<InvitationsForReadDto>();
    }

    public async Task<OneOf<List<InvitationsQueueReadDto>, Response>> GetInvitationRequestsByEntityIdAsync(Guid entityId)
    {
        var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsHidden, ResponseMessages.Entity, false);
        if (result is not null) return result;

        var customConfig = new TypeAdapterConfig();
        customConfig.ForType<Invitations, InvitationsQueueReadDto>()
            .Map(dest => dest.Role, src => src.StaffRole.ToString());

        var invitations = await _invitationUnitOfWork.GetInvitationRequestsByEntityIdAsync(entityId);
        
        return invitations.Adapt<List<InvitationsQueueReadDto>>(customConfig);
    }

    public async Task RegisteredUserCookies(ApplicationUser user, Guid entityId)
    {
        var jwToken = await _authService.GenerateJwtToken(_authService.CreateTokenClaims, user, entityId,false, true, null, false);
        var userData = new StringBuilder();
        userData.AppendLine($"UserId:'{user.Id}' Email:'{user.Email}' FirstName:'{user.FirstName}' LastName:'{user.LastName}' " +
            $"JwToken:'{jwToken.Token}' AccessTokenExpiresAt:'{jwToken.AccessTokenExpiresAt}' RefreshToken:'{jwToken.RefreshToken}' RefreshTokenExpiresAt:'{jwToken.RefreshTokenExpiresAt}'");
        var cookieOptions = new CookieOptions
        {
            HttpOnly = false,
            Expires = DateTime.UtcNow.AddHours(1),
            Secure = true,
            IsEssential = true,
        };
        _httpContextAccessor.HttpContext.Response.Cookies.Append("userData", userData.ToString(), cookieOptions);
    }

    public async Task RegisteredUserInvite(DateTime invitationDate, ApplicationUser user, string entityId)
    {
        var invitationResult = await _genericService.GetRecordExist(_invitationUnitOfWork,
                        i => i.EntityId == Guid.Parse(entityId)
                        && i.ApplicationUserId == null &&
                        i.InvitationDate == invitationDate);
        if (invitationResult.IsT0)
        {
            var invitation = invitationResult.AsT0;
            var entityUser = new EntityUsers
            {
                ApplicationUserId = user.Id,
                EntityId = Guid.Parse(entityId),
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
            user.EmailConfirmed = true;
            await _userManager.UpdateAsync(user);
            var roleName = Enum.GetName(typeof(Roles), 4);
            var role = _roleManager.FindByNameAsync(roleName).Result;
            var userRole = new ApplicationUserRole
            {
                UserId = user.Id,
                EntityId = Guid.Parse(entityId),
                RoleId = role.Id,
                CreatedAt = DateTime.UtcNow,
                IsEnabled = true
            };
            _dbContext.Add(userRole);
            await _dbContext.SaveChangesAsync();
        }
    }
}