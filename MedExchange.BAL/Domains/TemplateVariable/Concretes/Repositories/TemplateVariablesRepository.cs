namespace MedExchange.BAL.Domains.TemplateVariable.Concretes.Repositories
{
    public class TemplateVariablesRepository : BaseRepository<TemplateVariables>, ITemplateVariablesRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public TemplateVariablesRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }

        public async Task<List<TemplateVariablesForReadDto>> GetAllVariablesAsync(Guid entityId)
        {
            return await _table
                .Where(tv => tv.EntityId == entityId)
                .Select(
                tv => new TemplateVariablesForReadDto
                {
                    Id = tv.Id,
                    Key = tv.Key,
                    Value = tv.Value,
                    EntityId = tv.EntityId,
                    IsReadOnly = false
                }).ToListAsync();
        }
    }
}
