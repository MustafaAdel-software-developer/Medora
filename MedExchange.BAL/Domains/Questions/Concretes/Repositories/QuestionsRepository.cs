public class QuestionsRepository : BaseRepository<Questions>, IQuestionsRepository
{
    private readonly ISieveProcessor _sieveProcessor;
    public QuestionsRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor) : base(dbContext)
    {
        _sieveProcessor = sieveProcessor;
    }

    public async Task<List<Questions>> GetAllQuestionsByEntityIdAsync(Guid entityId, SieveModel sieveModel)
    {
        var questions = _table
            .Where(q => q.EntityId == entityId && q.Entity.IsEnabled && !q.Entity.IsHidden)
            .AsNoTracking();
        questions = _sieveProcessor.Apply(sieveModel, questions);
        return await questions.ToListAsync();
    }

    public async Task<int> GetAllQuestionsCountByEntityId(Guid entityId, SieveModel sieveModel)
    {
        var queryableQuestions = _table
           .AsNoTracking()
           .Where(q => q.EntityId == entityId && q.Entity.IsEnabled && !q.Entity.IsHidden);
        queryableQuestions = _sieveProcessor.Apply(sieveModel, queryableQuestions);
        var count = await queryableQuestions.CountAsync();
        return count;
    }
}