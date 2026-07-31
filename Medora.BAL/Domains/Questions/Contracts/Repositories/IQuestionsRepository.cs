public interface IQuestionsRepository : IBaseRepository<Questions>
{
    Task<List<Questions>> GetAllQuestionsByEntityIdAsync(Guid entityId, SieveModel sieveModel);
    Task<int> GetAllQuestionsCountByEntityId(Guid entityId, SieveModel sieveModel);
}