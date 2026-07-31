public class QuestionsUnitOfWork : BaseUnitOfWork<Questions>, IQuestionsUnitOfWork
{
    private readonly IQuestionsRepository _repository;

    public QuestionsUnitOfWork(IBaseRepository<Questions> repsitory, IQuestionsRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<QuestionsForReadDto>> GetAllQuestionsByEntityId(Guid entityId, SieveModel sieveModel)
    {
        var entityQuestions = await _repository.GetAllQuestionsByEntityIdAsync(entityId, sieveModel);
        var adaptedQuestions = entityQuestions.Adapt<List<QuestionsForReadDto>>();
        return adaptedQuestions;
    }

    public async Task<int> GetAllQuestionsCountByEntityId(Guid entityId, SieveModel sieveModel)
     => await _repository.GetAllQuestionsCountByEntityId(entityId, sieveModel);
}