namespace MedExchange.Common.Contracts.Services.CurrentUser
{
    public interface ICurrentUser
    {
        string GetUserId();

        string GetUserName();

        string GetEntityId();
        string GetIdentifierId();
        string GetUserEntityRole();
        string GetJTI();
        string ImpersonatedBy();
    }
}