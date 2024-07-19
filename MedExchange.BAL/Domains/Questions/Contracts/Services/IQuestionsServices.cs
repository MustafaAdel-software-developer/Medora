namespace MedExchange.BAL.Domains.Question.Contracts.Services
{
    public interface IQuestionsServices
    {
        Task<OneOf<QuestionsForReadDto, Response>> AddQuestion(Guid entityId, QuestionsForCreateDto dto);
        Task<OneOf<List<QuestionsForReadDto>, Response>> GetAllQuestionsByEntityId(Guid entityId, SieveModel sieveModel);
        Task<OneOf<List<QuestionsForReadDto>, Response>> DeleteSelectedQuestions(List<Guid> Ids);
        Task<OneOf<QuestionsForReadDto, Response>> EditQuestion(Guid QuestionId, QuestionsForUpdateDto dto);
    }
}
