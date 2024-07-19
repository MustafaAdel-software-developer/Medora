namespace MedExchange.BAL.Domains.Question.Concretes.Services
{
    public class QuestionsServices : IQuestionsServices
    {
        private readonly IQuestionsUnitOfWork _questionsUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly ICurrentUser _currentUser;
        public QuestionsServices(IQuestionsUnitOfWork questionsUnitOfWork, IGenericService genericService, IEntityUnitOfWork entityUnitOfWork, ICurrentUser currentUser)
        {
            _questionsUnitOfWork = questionsUnitOfWork;
            _genericService = genericService;
            _entityUnitOfWork = entityUnitOfWork;
            _currentUser = currentUser;
        }
        public async Task<OneOf<QuestionsForReadDto, Response>> AddQuestion(Guid entityId, QuestionsForCreateDto dto)
        {
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId, ResponseMessages.Entity, false);
            if (result is not null) return result;

            var adaptedDto = dto.Adapt<Questions>();
            adaptedDto.EntityId = entityId;
            adaptedDto.IsEnabled = true;

            var desirializedQuestion = JsonConvert.DeserializeObject<QuestionTemplateForCreateDto>(adaptedDto.Question);
            adaptedDto.QuestionBody = desirializedQuestion.Label;

            var createdQuestion = await _questionsUnitOfWork.CreateAsync(adaptedDto);

            return createdQuestion.Adapt<QuestionsForReadDto>();

        }

        public async Task<OneOf<List<QuestionsForReadDto>, Response>> GetAllQuestionsByEntityId(Guid entityId, SieveModel sieveModel)
        {
            var entityRecord = await _genericService.GetRecordExist(_entityUnitOfWork, i => i.Id == entityId);
            if (entityRecord.IsT1)
                return entityRecord.AsT1;
            var entity = entityRecord.AsT0;
            var createdQuestion = await _questionsUnitOfWork.GetAllQuestionsByEntityId(entityId, sieveModel);
            var filtredModel = new SieveModel();
            filtredModel.Filters = sieveModel.Filters;
            filtredModel.Sorts = sieveModel.Sorts;
            if (createdQuestion.Count > 0)
            {
                var count = await _questionsUnitOfWork.GetAllQuestionsCountByEntityId(entityId, filtredModel);
                createdQuestion[0].Count = count;
            }
            return createdQuestion;

        }

        public async Task<OneOf<List<QuestionsForReadDto>, Response>> DeleteSelectedQuestions(List<Guid> Ids)
        {
            foreach (var id in Ids)
            {
                var entityIdSecurityCheck = await _questionsUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == id, i => i.EntityId);
                if (entityIdSecurityCheck != Guid.Parse(_currentUser.GetEntityId()))
                    return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);
            }
            var recordsExistResult = await _genericService.RetrieveRecordsByExpressionAsync<Questions>(_questionsUnitOfWork, entity => Ids.Contains(entity.Id), false, null);

            if (recordsExistResult.IsT1 || recordsExistResult.AsT0.Count != Ids.Count)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.PleaseSelectTheRightQuestions);
            }

            var DeletedQuestion = await _questionsUnitOfWork.DeleteRange(Ids);
            return DeletedQuestion.Adapt<List<QuestionsForReadDto>>();

        }

        public async Task<OneOf<QuestionsForReadDto, Response>> EditQuestion(Guid QuestionId, QuestionsForUpdateDto dto)
        {
            var entityIdSecurityCheck = await _questionsUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == QuestionId, i => i.EntityId);
            if (entityIdSecurityCheck != Guid.Parse(_currentUser.GetEntityId()))
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var questionRecord = await _genericService.GetRecordExist(_questionsUnitOfWork, i => i.Id == QuestionId);
            if (questionRecord.IsT1)
                return questionRecord.AsT1;
            var question = questionRecord.AsT0;
            var desirializedQuestion = JsonConvert.DeserializeObject<QuestionTemplateForCreateDto>(dto.Question);
            question.QuestionBody = desirializedQuestion.Label;
            question.Question = dto.Question;
            question.IsEnabled = dto.IsEnabled;
            question.UpdatedAt = DateTime.UtcNow;

            var updatedQuestion = await _questionsUnitOfWork.UpdateAsync(question);
            return updatedQuestion.Adapt<QuestionsForReadDto>();

        }

    }
}
