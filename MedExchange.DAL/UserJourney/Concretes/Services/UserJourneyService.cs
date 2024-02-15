namespace MedExchange.DAL.UserJourne.Concretes.Services
{
    public class UserJourneyService : IUserJourneyService
    {
        private readonly IBaseUnitOfWork<Entity> _entityUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly IUserJourneyUnitOfWork _userJourneyUnitOfWork;

        public UserJourneyService(
            IBaseUnitOfWork<Entity> entityUnitOfWork,
            IGenericService genericService,
            IUserJourneyUnitOfWork userJourneyUnitOfWork
            )
        {
            _entityUnitOfWork = entityUnitOfWork;
            _genericService = genericService;
            _userJourneyUnitOfWork = userJourneyUnitOfWork;
        }

        public async Task<OneOf<UserJourneyForReadDto, Response>> GetLastRecord(Guid entityId)
        {
            var entityResult = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId, null, false);
            if (entityResult is not null)
                return entityResult;
            var lastRecord = await _userJourneyUnitOfWork.GetLastRecord(entityId);
            lastRecord.EntityType = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == entityId, e => e.EntityType);
            return lastRecord;
        }
    }
}
