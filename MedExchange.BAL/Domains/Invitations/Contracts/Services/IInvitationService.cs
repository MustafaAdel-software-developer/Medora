namespace MedExchange.BAL.Domains.Invitation.Contracts.Services
{
    public interface IInvitationService
    {
        Task RegisteredUserInvite(DateTime invitationDtae, ApplicationUser user, string entityId);

        Task RegisteredUserCookies(ApplicationUser user, Guid entityId);

        Task<OneOf<List<InvitationsQueueReadDto>, Response>> GetInvitationRequestsByEntityIdAsync(Guid entityId);
        Task<OneOf<InvitationsForReadDto, Response>> GetInvitationData(Guid invitationId);

    }
}