namespace MedExchange.BAL.Domains.EntityUserPreferences.Concretes.Services
{
    public class EntityUserPreferencesService : IEntityUserPreferencesService
    {
        private readonly IEntityUserPreferencesUnitOfWork _entityUserPreferencesUnitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWorks;
        private readonly IGenericService _genericService;

        public EntityUserPreferencesService(IEntityUserPreferencesUnitOfWork entityUserPreferencesUnitOfWork, 
                                            ICurrentUser currentUser, 
                                            IEntityUserUnitOfWorks entityUserUnitOfWorks,
                                            IGenericService genericService)
        {
            _entityUserPreferencesUnitOfWork = entityUserPreferencesUnitOfWork;
            _currentUser = currentUser;
            _entityUserUnitOfWorks = entityUserUnitOfWorks;
            _genericService = genericService;
        }

        public async Task MarkPracticeChecklistAsClosed()
        {
            var entityId = Guid.Parse(_currentUser.GetEntityId());
            var userId = _currentUser.GetUserId(); 
            var entityUserRecId = await _entityUserUnitOfWorks
                .GetSelectedColumnsByCondition(
                    eu => eu.EntityId == entityId && eu.ApplicationUserId == userId,
                    eu => eu.Id);

            var dto = new UserPreferenceForCreateOrUpdateDto
            {
                EntityUserId = entityUserRecId,
                Key = nameof(Dtos.UserPreferencesForReadDto.IsCheckListClosed),
                Value = Convert.ToInt32(true).ToString()
            };
            await _entityUserPreferencesUnitOfWork.ChangeUserPreferences(dto);    
        }
        
        public async Task MarkBannerAsRead()
        {
            var entityId = Guid.Parse(_currentUser.GetEntityId());
            var userId = _currentUser.GetUserId();
            var entityUserRecId = await _entityUserUnitOfWorks.GetSelectedColumnsByCondition(eu => eu.EntityId == entityId && eu.ApplicationUserId == userId, eu => eu.Id);

            var entityUserPreferences = await _entityUserPreferencesUnitOfWork.GetUserPreferences(entityUserRecId);

            if (entityUserPreferences is not null)
            {
                await _entityUserPreferencesUnitOfWork.ChangeUserPreferences(new UserPreferenceForCreateOrUpdateDto
                {
                    EntityUserId = entityUserRecId,
                    Key = nameof(UserPreferencesForReadDto.IsBannerRead),
                    Value = Convert.ToInt32(true).ToString()
                });
            }
        }

        public async Task<Response> SetDefaultPractice(Guid entityId, bool isDefaultPractice)
        {
            var userId = _currentUser.GetUserId();

            var targetEntityUserId = await _entityUserUnitOfWorks
                .GetSelectedColumnsByCondition(
                    eu => eu.EntityId == entityId && eu.ApplicationUserId == userId,
                    eu => eu.Id
                );

            var newDefaultEntity = new UserPreferenceForCreateOrUpdateDto
            {
                EntityUserId = targetEntityUserId,
                Key = nameof(UserPreferencesForReadDto.IsDefaultPractice),
                Value = Convert.ToInt32(isDefaultPractice).ToString()
            };


            var exists = await _entityUserPreferencesUnitOfWork.CheckUserPreferenceValue(newDefaultEntity);

            if (!exists) {
                var currentDefaultEntityUser = await _entityUserPreferencesUnitOfWork
                    .ReadRecordByExpressionAsync(p =>
                        p.Key == nameof(UserPreferencesForReadDto.IsDefaultPractice) &&
                        p.Value == Convert.ToInt32(true).ToString() &&
                        p.EntityUser.ApplicationUserId == userId);

                var currentDefaultEntityUserId = currentDefaultEntityUser?.EntityUserId;

                if (isDefaultPractice && targetEntityUserId != currentDefaultEntityUserId)
                {
                    await _entityUserPreferencesUnitOfWork.ChangeUserPreferences(newDefaultEntity);
                }

                if(currentDefaultEntityUserId.HasValue)
                {
                    await _entityUserPreferencesUnitOfWork.ChangeUserPreferences(new UserPreferenceForCreateOrUpdateDto
                    {
                        EntityUserId = currentDefaultEntityUserId.Value,
                        Key = nameof(UserPreferencesForReadDto.IsDefaultPractice),
                        Value = Convert.ToInt32(false).ToString()
                    });
                }
            }
            
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Entity));
        }

    }
}