public class BaseRepository<T> : IBaseRepository<T>
        where T : BaseEntity
{
    public ApplicationDbContext DbContext { get; }
    protected readonly DbSet<T> _table;
    public BaseRepository(ApplicationDbContext dbContext)
    {
        DbContext = dbContext;
        _table = DbContext.Set<T>();
    }

    public virtual async Task<T> GetByIdAsync(Guid? id) => await _table.AsSplitQuery().FirstOrDefaultAsync(p => p.Id == id);

    public virtual async Task<List<T>> GetAllAsync() => await _table.AsSplitQuery().ToListAsync();
    public virtual async Task<int> GetCountAsync()
    {
        return await _table.AsSplitQuery().CountAsync();
    }
    public virtual async Task<T> GetRecordByExpressionAsync(Expression<Func<T, bool>> expression)
     => await _table.AsSplitQuery().FirstOrDefaultAsync(expression);

    public virtual async Task<List<T>> GetRecordsByExpressionAsync(Expression<Func<T, bool>> expression)
        => await _table.AsSplitQuery().Where(expression).ToListAsync();

    public virtual async Task<T> AddAsync(T entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        return (await _table.AddAsync(entity)).Entity;
    }

    public virtual async Task<T> EditAsync(T entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return _table.Update(entity).Entity;
    }

    public virtual async Task<T> DeleteAsync(Guid id)
    {
        T entity = await GetByIdAsync(id);
        entity.DeletedAt = DateTime.UtcNow;
        entity.IsDeleted = true;
        _table.Update(entity);
        return entity;
    }

    public async Task<bool> IsRecordExistByExpression(Expression<Func<T, bool>> expression)
    {
        return await _table.AsSplitQuery().AnyAsync(expression);
    }
    public async Task<bool> CheckIdsExistAsync(IEnumerable<Guid> ids)
    {
        var existingIds = await _table
            .Where(e => ids.Contains(e.Id))
            .AsSplitQuery()
            .Select(e => e.Id)
            .ToListAsync();

        return ids.All(id => existingIds.Contains(id));
    }
    public virtual async Task<List<T>> DeleteRecordByExpressionAsync(Expression<Func<T, bool>> expression)
    {
        List<T> entities = await _table.AsSplitQuery().Where(expression).ToListAsync();
        _table.RemoveRange(entities);
        return entities;
    }
    public IQueryable<T> GetUntrackedEntities() => _table.AsSplitQuery().AsNoTracking();

    public virtual async Task<List<T>> AddRangeAsync(IEnumerable<T> entities)
    {
        foreach (var entity in entities)
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.Id = Guid.NewGuid();
        }

        await _table.AddRangeAsync(entities);
        return entities.ToList();
    }
    public virtual async Task<List<T>> DeleteRangeAsync(List<Guid> ids)
    {
        List<T> entities = await _table.AsSplitQuery().Where(e => ids.Contains(e.Id)).ToListAsync();

        foreach (var entity in entities)
        {
            entity.DeletedAt = DateTime.UtcNow;
            entity.IsDeleted = true;
        }
        _table.UpdateRange(entities);
        return entities;
    }
    public async Task<T> GetRecordByExpressionAsyncTracked(Expression<Func<T, bool>> expression)
        => await _table.AsTracking().AsSplitQuery().FirstOrDefaultAsync(expression);

    public virtual async Task<List<T>> EditRangeAsync(IEnumerable<T> entities)
    {
        foreach (var entity in entities)
        {
            entity.UpdatedAt = DateTime.UtcNow;
        }

        _table.UpdateRange(entities);
        return entities.ToList();
    }

    public virtual async Task<TResult> GetSelectedColumnsByConditionAsync<TResult>(
         Expression<Func<T, bool>> condition,
         Expression<Func<T, TResult>> selector)
    {
        return await _table.AsNoTracking().AsSplitQuery().Where(condition).Select(selector).FirstOrDefaultAsync();
    }
    public virtual async Task<List<TResult>> GetSelectedColumnsByConditionToListAsync<TResult>(
     Expression<Func<T, bool>> condition,
     Expression<Func<T, TResult>> selector)
    {
        return await _table.AsNoTracking().AsSplitQuery().Where(condition).Select(selector).ToListAsync();
    }

    public async Task<T> GetRecordWithIgnoreQueryFilterByExpressionAsync(Expression<Func<T, bool>> expression)
     => await _table.IgnoreQueryFilters().AsSplitQuery().FirstOrDefaultAsync(expression);

    public async Task<int> GetCountForFilterQuery(SieveModel sieveModel, ISieveProcessor sieveProcessor)
    {
        var queryableEntities = _table
            .AsNoTracking().AsSplitQuery();
        queryableEntities = sieveProcessor.Apply(sieveModel, queryableEntities);
        var count = await queryableEntities.CountAsync();
        return count;
    }

    public async Task<T?> ReadRecordWithIncludesAsync(
        Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IQueryable<T>> include,
        bool disableTracking = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<T> query = _table;

        if (disableTracking)
            query = query.AsNoTracking();

        if (include is not null)
            query = include(query);

        return await query.FirstOrDefaultAsync(predicate, cancellationToken);
    }
}