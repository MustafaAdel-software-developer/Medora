namespace MedExchange.BAL.Domains.Team.Concretes.Services
{
    public class TeamsService : ITeamsService
    {
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWorks;
        private readonly ITeamsUnitOfWork _teamsUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly IBaseUnitOfWork<TeamsEntityUsers> _teamsEntityUsersUnitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IHubContext<NotificationHub, INotificationHubClient> _notify;
        private readonly IUserService _userService;

        public TeamsService(IEntityUserUnitOfWorks entityUserUnitOfWorks, ITeamsUnitOfWork teamsUnitOfWork,
            IGenericService genericService, IBaseUnitOfWork<TeamsEntityUsers> teamsEntityUsersUnitOfWork,
            UserManager<ApplicationUser> userManager, IEntityUnitOfWork entityUnitOfWork,
            IHubContext<NotificationHub, INotificationHubClient> notify, IUserService userService, ICurrentUser currentUser)
        {
            _entityUserUnitOfWorks = entityUserUnitOfWorks;
            _teamsUnitOfWork = teamsUnitOfWork;
            _genericService = genericService;
            _teamsEntityUsersUnitOfWork = teamsEntityUsersUnitOfWork;
            _userManager = userManager;
            _entityUnitOfWork = entityUnitOfWork;
            _currentUser = currentUser;
            _notify = notify;
            _userService = userService;
        }

        public async Task<Response> CreateEntityTeam(Guid entityId, TeamsForCreateDto teamsForCreateDto)
        {
            var team = new Teams
            {
                EntityId = entityId,
                Name = teamsForCreateDto.Name,
                IsEnabled = true,
            };

            if (!teamsForCreateDto.TeamEntityUsersIds.IsNullOrEmpty())
            {
                var membersIds = teamsForCreateDto.TeamEntityUsersIds;

                // Check if any members are providers
                var providerIds = await _entityUserUnitOfWorks.GetSelectedColumnsByConditionToListAsync(
                    eu => membersIds.Contains(eu.Id) && eu.IsProvider,
                    eu => eu.Id);

                if (!providerIds.Any())
                {
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.AtLeastOneProviderRequired);
                }

                var existingIds = await _entityUserUnitOfWorks.GetSelectedColumnsByConditionToListAsync(eu =>
                    membersIds.Contains(eu.Id) && eu.EntityId == entityId && eu.IsEnabled && eu.IsCertified && eu.IsApproved,
                    eu => new { eu.Id, eu.ApplicationUserId });

                if (!membersIds.All(id => existingIds.Select(ids => ids.Id).Contains(id)))
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UsersNotAllowedToJoinTeam);

                var applicationUserIds = existingIds.Select(ids => ids.ApplicationUserId).ToList();
                var adminsIds = new List<string>();

                foreach (var userId in applicationUserIds)
                {
                    // Fetch the user's role for the entity
                    var role = await _userService.GetEntityUserRole(entityId, userId);

                    // Check if the user is an admin
                    if (role.HasValue && role.Value == Roles.Admin)
                    {
                        adminsIds.Add(userId);
                    }
                }

                var adminProvidersIds = await _entityUserUnitOfWorks.GetSelectedColumnsByConditionToListAsync(
                    eu => adminsIds.Contains(eu.ApplicationUserId) && eu.IsProvider,
                    eu => eu.ApplicationUserId);
                if (!adminsIds.All(id => adminProvidersIds.Contains(id)))
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.CannotAddAdminToTeam);

                var createdTeam = await _teamsUnitOfWork.CreateAsync(team);

                if (providerIds.Any())
                {
                    createdTeam.ProviderExists = true;
                    await _teamsUnitOfWork.UpdateAsync(createdTeam);
                }

                var teamEntityUsers = membersIds.Select(entityUserId => new TeamsEntityUsers
                {
                    TeamId = team.Id,
                    EntityUserId = entityUserId
                }).ToList();

                var notification = new UserTeamsProviderNotification
                {
                    NotifyTo = entityId.ToString(),
                    Action = "RefreshToken"
                };

                foreach (var userId in applicationUserIds)
                {
                    var userConnectionId = await _userService.GetUserConnectionId(userId.ToString());
                    await _notify.Clients.Client(userConnectionId).NotifyTeamTracking(notification);
                }

                await _teamsEntityUsersUnitOfWork.AddRangeAsync(teamEntityUsers);
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Created($"{teamsForCreateDto.Name} {ResponseMessages.Team}"));
            }

            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.AtLeastOneProviderRequired);
        }

        public async Task<Response> UpdateEntityTeam(Guid teamId, TeamsForUpdateDto teamsForUpdateDto)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var isAuthorized = await _teamsUnitOfWork
                .IsRecordExistByExpressionAsync(t => t.Id == teamId && t.EntityId == tokenEntityId);
            if (!isAuthorized)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var teamRecord = await _teamsUnitOfWork.ReadRecordByExpressionAsync(t => t.Id == teamId);
            if (teamRecord.Name != teamsForUpdateDto.Name)
            {
                teamRecord.Name = teamsForUpdateDto.Name;
                await _teamsUnitOfWork.UpdateAsync(teamRecord);
            }

            // Fetch current members
            var existingMembersIds = await _teamsEntityUsersUnitOfWork
            .GetSelectedColumnsByConditionToListAsync(teu => teu.TeamId == teamId, teu => teu.EntityUserId);

            // Determine members to add and remove
            var membersToAdd = teamsForUpdateDto.TeamEntityUsersIds.Except(existingMembersIds).ToList();
            var membersToRemove = existingMembersIds.Except(teamsForUpdateDto.TeamEntityUsersIds).ToList();

            // Validate new members
            if (membersToAdd.Any())
            {
                var validMembers = await _entityUserUnitOfWorks
                    .GetSelectedColumnsByConditionToListAsync(eu =>
                        membersToAdd.Contains(eu.Id) && eu.EntityId == tokenEntityId &&
                        eu.IsEnabled && eu.IsCertified && eu.IsApproved,
                        eu => new { eu.Id, eu.ApplicationUserId });

                if (!membersToAdd.All(id => validMembers.Select(v => v.Id).Contains(id)))
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.UsersNotAllowedToJoinTeam);

                // Ensure admins are providers
                var adminUserIds = new List<string>();
                foreach (var userId in validMembers.Select(vm => vm.ApplicationUserId))
                {
                    // Fetch the user's role for the entity
                    var role = await _userService.GetEntityUserRole(tokenEntityId, userId);

                    // Check if the user is an admin
                    if (role.HasValue && role.Value == Roles.Admin)
                    {
                        adminUserIds.Add(userId);
                    }
                }

                var adminProviderIds = await _entityUserUnitOfWorks.GetSelectedColumnsByConditionToListAsync(
                    eu => adminUserIds.Contains(eu.ApplicationUserId) && eu.IsProvider, eu => eu.ApplicationUserId);

                if (!adminUserIds.All(id => adminProviderIds.Contains(id)))
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.CannotAddAdminToTeam);
            }

            // Combine the final list of team members
            var finalMemberIds = existingMembersIds
                .Except(membersToRemove) // Remove members to be deleted
                .Union(membersToAdd)     // Add new members
                .ToList();

            // Check if any members in the final list are providers
            var providerIds = await _entityUserUnitOfWorks.GetSelectedColumnsByConditionToListAsync(
                eu => finalMemberIds.Contains(eu.Id) && eu.IsProvider && eu.IsCertified,
                eu => eu.Id);

            // Ensure at least one provider exists in the final team
            if (!providerIds.Any())
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.AtLeastOneProviderRequired);

            // Remove old members
            if (membersToRemove.Any())
            {
                var entitiesToRemove = await _teamsEntityUsersUnitOfWork
                    .GetSelectedColumnsByConditionToListAsync(teu => membersToRemove.Contains(teu.EntityUserId) && teu.TeamId == teamId, teu => teu.Id);
                await _teamsEntityUsersUnitOfWork.DeleteRange(entitiesToRemove);
            }

            // Add new members
            if (membersToAdd.Any())
            {
                var teamEntityUsers = membersToAdd.Select(entityUserId => new TeamsEntityUsers
                {
                    TeamId = teamId,
                    EntityUserId = entityUserId
                }).ToList();

                await _teamsEntityUsersUnitOfWork.AddRangeAsync(teamEntityUsers);
            }

            teamRecord.ProviderExists = providerIds.Any();
            await _teamsUnitOfWork.UpdateAsync(teamRecord);

            var notification = new UserTeamsProviderNotification
            {
                NotifyTo = teamRecord.EntityId.ToString(),
                Action = "RefreshToken"
            };

            var teamEntityUserIds = await _teamsEntityUsersUnitOfWork.GetSelectedColumnsByConditionToListAsync(teu => teu.TeamId == teamRecord.Id, teu => teu.EntityUserId);
            var combinedEntityUserIds = membersToRemove.Union(teamEntityUserIds).ToList();
            var applicationUserIds = await _entityUserUnitOfWorks.GetSelectedColumnsByConditionToListAsync(eu => combinedEntityUserIds.Contains(eu.Id), eu => eu.ApplicationUserId);

            foreach (var userId in applicationUserIds)
            {
                var userConnectionId = await _userService.GetUserConnectionId(userId.ToString());
                await _notify.Clients.Client(userConnectionId).NotifyTeamTracking(notification);
            }

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated($"{teamsForUpdateDto.Name} {ResponseMessages.Team}"));
        }

        public async Task<Response> DeleteTeamEntityUsers(Guid teamId, List<Guid> entityUsersIds)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var isAuthorized = await _teamsUnitOfWork.IsRecordExistByExpressionAsync(t => t.Id == teamId && t.EntityId == tokenEntityId);
            if (!isAuthorized)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var uniqueEntityUsersIds = entityUsersIds.ToHashSet();

            var existingEntityUsers = await _teamsEntityUsersUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                    teu => teu.TeamId == teamId && uniqueEntityUsersIds.Contains(teu.EntityUserId),
                    teu => teu.Id);

            if (!existingEntityUsers.Any())
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NoMatchingUsersInTeam);

            await _teamsEntityUsersUnitOfWork.DeleteRange(existingEntityUsers);

            var team = await _teamsUnitOfWork.ReadRecordByExpressionAsync(t => t.Id == teamId);
            if (team.ProviderExists)
            {
                // Check remaining members for at least one provider
                var remainingEntityUsers = await _teamsEntityUsersUnitOfWork
                    .ReadRecordsByExpressionAsync(teu => teu.TeamId == teamId);

                var providerIds = await _entityUserUnitOfWorks
                    .GetSelectedColumnsByConditionToListAsync(
                        eu => remainingEntityUsers.Select(teu => teu.EntityUserId).Contains(eu.Id) && eu.IsProvider,
                        eu => eu.Id);

                if (!providerIds.Any())
                {
                    team.ProviderExists = false;
                    await _teamsUnitOfWork.UpdateAsync(team);
                }
            }

            var notification = new UserTeamsProviderNotification
            {
                NotifyTo = team.EntityId.ToString(),
                Action = "RefreshToken"
            };

            var teamEntityUserIds = await _teamsEntityUsersUnitOfWork.GetSelectedColumnsByConditionToListAsync(teu => teu.TeamId == team.Id, teu => teu.EntityUserId);
            var applicationUserIds = await _entityUserUnitOfWorks.GetSelectedColumnsByConditionToListAsync(eu => teamEntityUserIds.Contains(eu.Id), eu => eu.ApplicationUserId);

            foreach (var userId in applicationUserIds)
            {
                var userConnectionId = await _userService.GetUserConnectionId(userId.ToString());
                await _notify.Clients.Client(userConnectionId).NotifyTeamTracking(notification);
            }

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.UsersRemovedFromTeam);
        }

        public async Task<Response> DeleteEntityTeam(Guid teamId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var isAuthorized = await _teamsUnitOfWork.IsRecordExistByExpressionAsync(t => t.Id == teamId && t.EntityId == tokenEntityId);
            if (!isAuthorized)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var team = await _teamsUnitOfWork.ReadRecordByExpressionAsync(t => t.Id == teamId);
            var teamEntityUserIds = await _teamsEntityUsersUnitOfWork.GetSelectedColumnsByConditionToListAsync(teu => teu.TeamId == team.Id, teu => teu.EntityUserId);
            var applicationUserIds = await _entityUserUnitOfWorks.GetSelectedColumnsByConditionToListAsync(eu => teamEntityUserIds.Contains(eu.Id), eu => eu.ApplicationUserId);
            var teamUsersIds = await _teamsEntityUsersUnitOfWork.GetSelectedColumnsByConditionToListAsync(tu => tu.TeamId == teamId, tu => tu.Id);
            if (teamUsersIds.Any())
                await _teamsEntityUsersUnitOfWork.DeleteRange(teamUsersIds);

            await _teamsUnitOfWork.DeleteAsync(teamId);

            var notification = new UserTeamsProviderNotification
            {
                NotifyTo = team.EntityId.ToString(),
                Action = "RefreshToken"
            };

            foreach (var userId in applicationUserIds)
            {
                var userConnectionId = await _userService.GetUserConnectionId(userId.ToString());
                await _notify.Clients.Client(userConnectionId).NotifyTeamTracking(notification);
            }

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Deleted(ResponseMessages.Team));
        }

        public async Task<OneOf<List<EntityUsersForReadDto>, Response>> GetEntityUsersToJoinTeam(Guid entityId)
        {
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsHidden, ResponseMessages.Entity, false);
            if (result is not null) return result;

            var entityUsers = await _entityUserUnitOfWorks.ReadRecordsByExpressionAsync(eu => eu.EntityId == entityId && eu.IsEnabled && eu.IsCertified && eu.IsApproved);

            var entityUsersForReadDtos = new List<EntityUsersForReadDto>();
            foreach (var entityUser in entityUsers)
            {
                var userResult = await _genericService.GetUserById(entityUser.ApplicationUserId, false);
                var user = userResult.AsT0;
                if (user is not null)
                {
                    var userNameFormat = new NamingFormatter()
                    {
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        NamingFormatterType = "FL"
                    };
                    var fullName = userNameFormat.ToString();

                    // Use the GetEntityUserRole method to fetch the user's role for the entity
                    var role = await _userService.GetEntityUserRole(entityUser.EntityId, entityUser.ApplicationUserId);

                    // Get the role name (if needed)
                    var roleName = role?.ToString() ?? string.Empty;

                    if (roleName == "Admin" && !entityUser.IsProvider)
                        continue;

                    var userEmail = await _userManager
                        .Users
                        .Where(u => u.Id == entityUser.ApplicationUserId)
                        .Select(u => u.Email)
                        .FirstOrDefaultAsync();

                    var entityUsersForReadDto = new EntityUsersForReadDto
                    {
                        ApplicationUserId = entityUser.ApplicationUserId,
                        EntityUserId = entityUser.Id,
                        Name = fullName,
                        LastCertifiedDate = entityUser.LastCertifiedDate,
                        Role = roleName,
                        IsCertified = entityUser.IsCertified,
                        IsEnabled = entityUser.IsEnabled,
                        Email = userEmail,
                        IsOwner = entityUser.IsOwner,
                        IsProvider = entityUser.IsProvider,
                    };

                    entityUsersForReadDtos.Add(entityUsersForReadDto);
                }
            }

            return entityUsersForReadDtos;
        }

        public async Task<OneOf<TeamDetailsForReadDto, Response>> GetTeamData(Guid teamId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _teamsUnitOfWork
                .IsRecordExistByExpressionAsync(t => t.Id == teamId && t.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var entityUsersInThisTeam = await _teamsEntityUsersUnitOfWork.GetSelectedColumnsByConditionToListAsync(teu => teu.TeamId == teamId, teu => teu.EntityUsers);

            var entityUsersForReadDtos = new List<EntityUsersForReadDto>();
            foreach (var entityUser in entityUsersInThisTeam)
            {
                var userResult = await _genericService.GetUserById(entityUser.ApplicationUserId, false);
                var user = userResult.AsT0;
                if (user is not null)
                {
                    var userNameFormat = new NamingFormatter()
                    {
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        NamingFormatterType = "FL"
                    };
                    var fullName = userNameFormat.ToString();

                    // Use the GetEntityUserRole method to fetch the user's role for the entity
                    var role = await _userService.GetEntityUserRole(entityUser.EntityId, entityUser.ApplicationUserId);

                    // Get the role name (if needed)
                    var roleName = role?.ToString() ?? string.Empty;

                    var userEmail = await _userManager
                        .Users
                        .Where(u => u.Id == entityUser.ApplicationUserId)
                        .Select(u => u.Email)
                        .FirstOrDefaultAsync();

                    var entityUsersForReadDto = new EntityUsersForReadDto
                    {
                        ApplicationUserId = entityUser.ApplicationUserId,
                        EntityUserId = entityUser.Id,
                        Name = fullName,
                        LastCertifiedDate = entityUser.LastCertifiedDate,
                        Role = roleName,
                        IsCertified = entityUser.IsCertified,
                        IsEnabled = entityUser.IsEnabled,
                        Email = userEmail,
                        IsOwner = entityUser.IsOwner,
                        IsProvider = entityUser.IsProvider,
                    };

                    entityUsersForReadDtos.Add(entityUsersForReadDto);
                }
            }
            var teamData = await _teamsUnitOfWork.GetSelectedColumnsByCondition(t => t.Id == teamId, t =>
                new TeamsForReadDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    IsEnabled = t.IsEnabled,
                    CreatedAt = t.CreatedAt,
                    EntityUsersCount = t.TeamsEntityUsers.Count(),
                });
            return new TeamDetailsForReadDto { Team = teamData, EntityUsers = entityUsersForReadDtos };
        }

        public async Task<List<TeamsForReadDto>> GetEntityTeams(Guid entityId)
        {
            var entityTeams = await _teamsUnitOfWork.GetSelectedColumnsByConditionToListAsync(t => t.EntityId == entityId, t =>
                new TeamsForReadDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    IsEnabled = t.IsEnabled,
                    CreatedAt = t.CreatedAt,
                    EntityUsersCount = t.TeamsEntityUsers.Count(),
                });
            return entityTeams;
        }

        public async Task<List<string>> GetEntityUsersContactInfoForOrder(Guid entityId, string assignedProviderId, OrderType orderType, bool hasSMS)
        {
            var filteredEntityUsers = await GetEntityUsersForOrder(entityId, assignedProviderId, orderType);

            var finalEmailsList = filteredEntityUsers
                .Select(eu => eu.Email)
                .Where(email => !string.IsNullOrEmpty(email))
                .Distinct()
                .ToList();

            var finalPhonesList = filteredEntityUsers
                .Select(eu => eu.PhoneNumber)
                .Where(phone => !string.IsNullOrEmpty(phone))
                .Distinct()
                .ToList();
            return hasSMS ? finalPhonesList : finalEmailsList;
        }

        public async Task<List<EntityUserForNotificationDto>> GetEntityUsersForOrder(Guid entityId, string assignedProviderId, OrderType orderType)
        {
            // Fetch EntityUsers for the given entity
            var entityUsers = await _entityUserUnitOfWorks.GetEntityUsersWithApplicationUsersAsync(
                eu => eu.EntityId == entityId && eu.IsCertified);

            if (entityUsers == null || !entityUsers.Any())
                return new List<EntityUserForNotificationDto>();

            var entityUserIds = entityUsers.Select(eu => eu.Id).ToHashSet();

            // Fetch all team-user relationships for these EntityUsers
            var teamsEntityUsers = await _teamsEntityUsersUnitOfWork.ReadRecordsByExpressionAsync(
                teu => entityUserIds.Contains(teu.EntityUserId));

            // EntityUsers not in any team
            var entityUserIdsWithoutTeams = entityUserIds.Except(
                teamsEntityUsers.Select(teu => teu.EntityUserId)).ToHashSet();

            // Fetch EntityUsers without teams
            var entityUsersWithoutTeams = await _entityUserUnitOfWorks.GetEntityUsersWithApplicationUsersAsync(
                eu => entityUserIdsWithoutTeams.Contains(eu.Id));


            var entityUsersWithoutTeamsData = entityUsersWithoutTeams
                .Select(eu => new EntityUserForNotificationDto
                {
                    ApplicationUserId = eu.ApplicationUserId,
                    EntityId = eu.EntityId,
                    Id = eu.Id,
                    Email = eu.ApplicationUser?.Email,
                    PhoneNumber = eu.ApplicationUser?.PhoneNumber
                })
                .ToList();

            // Fetch IDs of teams with providers
            var teamsWithProvidersIds = await _teamsUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                t => t.TeamsEntityUsers.Any(teu => entityUserIds.Contains(teu.EntityUserId) && teu.EntityUsers.IsProvider),
                t => t.Id
            );

            // Categorize team memberships
            var entityUserIdsInTeamsWithProviders = teamsEntityUsers
                .Where(teu => teamsWithProvidersIds.Contains(teu.TeamId))
                .Select(teu => teu.EntityUserId)
                .ToHashSet();

            var entityUserIdsInTeamsWithoutProviders = teamsEntityUsers
                .Where(teu => !teamsWithProvidersIds.Contains(teu.TeamId))
                .Select(teu => teu.EntityUserId)
                .ToHashSet();

            // Prepare filtered EntityUser list
            var filteredEntityUsers = new List<EntityUserForNotificationDto>();

            var assignedProviderEntityId = await _entityUserUnitOfWorks.GetSelectedColumnsByCondition(
                    eu => eu.ApplicationUserId == assignedProviderId, eu => eu.Id);

            var roles = await _userService.GetEntityUserRoles(entityId, entityUsers.Select(eu => eu.ApplicationUserId).ToList());

            // Check roles and add entity users
            foreach (var entityUser in entityUsers)
            {
                // Fetch the user's role for the entity

                // Check if the user is an admin
                if (roles.TryGetValue(entityUser.ApplicationUserId, out var role) && role.HasValue && role.Value == Roles.Admin)
                {
                    filteredEntityUsers.Add(new EntityUserForNotificationDto
                    {
                        ApplicationUserId = entityUser.ApplicationUserId,
                        EntityId = entityUser.EntityId,
                        Id = entityUser.Id,
                        Email =  entityUser.ApplicationUser?.Email,
                        PhoneNumber = entityUser.ApplicationUser?.PhoneNumber
                    });
                }
                // Check if the EntityUser is in a team with the assigned provider
                else if (entityUserIdsInTeamsWithProviders.Contains(entityUser.Id) &&
                         teamsEntityUsers.Any(teu1 => teu1.EntityUserId == entityUser.Id &&
                                                      teamsEntityUsers.Any(teu2 => teu2.EntityUserId == assignedProviderEntityId &&
                                                                                   teu1.TeamId == teu2.TeamId)))
                {
                    filteredEntityUsers.Add(new EntityUserForNotificationDto
                    {
                        ApplicationUserId = entityUser.ApplicationUserId,
                        EntityId = entityUser.EntityId,
                        Id = entityUser.Id,
                        Email = entityUser.ApplicationUser?.Email,
                        PhoneNumber = entityUser.ApplicationUser?.PhoneNumber
                    });
                }
                // Check if the order is external and the EntityUser is in a team without providers
                else if (orderType == OrderType.External && entityUserIdsInTeamsWithoutProviders.Contains(entityUser.Id))
                {
                    filteredEntityUsers.Add(new EntityUserForNotificationDto
                    {
                        ApplicationUserId = entityUser.ApplicationUserId,
                        EntityId = entityUser.EntityId,
                        Id = entityUser.Id,
                        Email = entityUser.ApplicationUser?.Email,
                        PhoneNumber = entityUser.ApplicationUser?.PhoneNumber
                    });
                }
            }

            // Combine and return distinct EntityUsers
            return filteredEntityUsers
                .Concat(entityUsersWithoutTeamsData)
                .GroupBy(eu => eu.Id)
                .Select(g => g.First())
                .ToList();
        }
    }
}