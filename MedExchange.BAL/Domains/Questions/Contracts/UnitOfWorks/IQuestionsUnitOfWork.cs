public interface IQuestionsUnitOfWork : IBaseUnitOfWork<Questions>
{
    Task<List<QuestionsForReadDto>> GetAllQuestionsByEntityId(Guid entityId, SieveModel sieveModel);
    Task<int> GetAllQuestionsCountByEntityId(Guid entityId, SieveModel sieveModel);
}