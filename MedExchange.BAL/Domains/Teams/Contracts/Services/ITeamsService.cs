namespace MedExchange.BAL.Domains.Team.Contracts.Services
{
    public interface ITeamsService
    {
        Task<Response> CreateEntityTeam(Guid entityId, TeamsForCreateDto teamsForCreateDto);
        Task<Response> UpdateEntityTeam(Guid teamId, TeamsForUpdateDto teamsForUpdateDto);
        Task<OneOf<List<EntityUsersForReadDto>, Response>> GetEntityUsersToJoinTeam(Guid entityId);
        Task<OneOf<TeamDetailsForReadDto, Response>> GetTeamData(Guid teamId);
        Task<List<TeamsForReadDto>> GetEntityTeams(Guid entityId);
        Task<Response> DeleteTeamEntityUsers(Guid teamId, List<Guid> entityUsersIds);
        Task<Response> DeleteEntityTeam(Guid teamId);
        Task<List<string>> GetEntityUsersContactInfoForOrder(Guid entityId, string assignedProviderId, OrderType orderType, bool hasSMS);
        Task<List<EntityUserForNotificationDto>> GetEntityUsersForOrder(Guid entityId, string assignedProviderId, OrderType orderType);
    }
}
