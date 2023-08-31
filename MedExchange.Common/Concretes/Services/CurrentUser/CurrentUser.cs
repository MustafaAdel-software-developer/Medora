namespace MedExchange.Common.Concretes.Services.CurrentUser
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public HttpContext Context { get; set; }

        public CurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            Context = _httpContextAccessor.HttpContext;
        }

        public string GetUserId() => Context?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        public string GetUserName() => Context?.User?.FindFirstValue(ClaimTypes.Name);

        public string GetEntityId() => Context?.User?.FindFirstValue("EntityId");

        public string GetIdentifierId() => Context?.User?.FindFirstValue("IdentifireId");

        public string GetUserEntityRole() => Context?.User?.FindFirstValue(ClaimTypes.Role);

        public string GetJTI() => Context?.User?.FindFirstValue("jti");

        public string ImpersonatedBy() => Context?.User?.FindFirstValue("ImpersonatedBy");

    }
}