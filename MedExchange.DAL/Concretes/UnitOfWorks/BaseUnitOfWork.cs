public class BaseUnitOfWork<T> : IBaseUnitOfWork<T>, IAsyncDisposable
        where T : BaseEntity
{
    protected readonly IBaseRepository<T> _repo;
    private bool _disposed;

    public BaseUnitOfWork(IBaseRepository<T> repsitory)
    {
        _repo = repsitory;
    }

    public virtual async Task<List<T>> ReadAsync()
    {
        return await _repo.GetAllAsync();
    }

    public virtual async Task<T> ReadByIdAsync(Guid id)
    {
        return await _repo.GetByIdAsync(id);
    }

    public virtual async Task<T> ReadRecordByExpressionAsync(Expression<Func<T, bool>> expression)
    {
        return await _repo.GetRecordByExpressionAsync(expression);
    }

    public virtual async Task<T> ReadRecordByExpressionAsyncTracked(Expression<Func<T, bool>> expression)
    {
        return await _repo.GetRecordByExpressionAsyncTracked(expression);
    }

    public virtual async Task<List<T>> ReadRecordsByExpressionAsync(Expression<Func<T, bool>> expression)
    {
        return await _repo.GetRecordsByExpressionAsync(expression);
    }

    public virtual async Task<T> CreateAsync(T entity)
    {
        return await ExecuteAsync(() => _repo.AddAsync(entity));
    }

    public virtual async Task<T> UpdateAsync(T entity)
    {
        return await ExecuteAsync(() => _repo.EditAsync(entity));
    }

    public virtual async Task<T> DeleteAsync(Guid id)
    {
        return await ExecuteAsync(() => _repo.DeleteAsync(id));
    }

    public virtual async Task<T> ExecuteAsync(Func<Task<T>> func)
    {
        T entity = await func();
        await SaveChangesAsync();
        return entity;
    }

    public virtual async Task<List<T>> ExecuteAllAsync(Func<Task<List<T>>> func)
    {
        List<T> entities = await func();
        await SaveChangesAsync();
        return entities;
    }

    protected virtual async Task SaveChangesAsync()
    {
        await _repo.DbContext.SaveChangesAsync();
    }

    public async Task<bool> IsRecordExistByExpressionAsync(Expression<Func<T, bool>> expression)
    {
        return await _repo.IsRecordExistByExpression(expression);
    }

    public IQueryable<T> ReadUntrackedEntities() => _repo.GetUntrackedEntities();

    public virtual async Task<bool> DeleteRecordByExpression(Expression<Func<T, bool>> expression)
    {
        await _repo.DeleteRecordByExpressionAsync(expression);
        await SaveChangesAsync();
        return true;
    }

    public virtual async Task<List<T>> AddRangeAsync(IEnumerable<T> entities)
    {
        return await ExecuteAllAsync(() => _repo.AddRangeAsync(entities));
    }

    public async Task<List<T>> UpdateRangeAsync(IEnumerable<T> entities)
     => await ExecuteAllAsync(() => _repo.EditRangeAsync(entities));

    public Task<TResult> GetSelectedColumnsByCondition<TResult>(Expression<Func<T, bool>> condition, Expression<Func<T, TResult>> selector)
    {
        return _repo.GetSelectedColumnsByConditionAsync(condition, selector);
    }

    public virtual async Task<List<TResult>> GetSelectedColumnsByConditionToListAsync<TResult>(
            Expression<Func<T, bool>> condition,
            Expression<Func<T, TResult>> selector)
    {
        return await _repo.GetSelectedColumnsByConditionToListAsync(condition, selector);
    }

    public async Task<T> ReadRecordWithIgnoreQueryFilterByExpressionAsync(Expression<Func<T, bool>> expression)
    => await _repo.GetRecordWithIgnoreQueryFilterByExpressionAsync(expression);

    public virtual async Task<int> GetCountAsync()
    => await _repo.GetCountAsync();

    public async Task<int> GetCountForFilterQuery(SieveModel sieveModel, ISieveProcessor sieveProcessor)
    => await _repo.GetCountForFilterQuery(sieveModel, sieveProcessor);

    public async Task<T?> ReadRecordWithIncludesAsync(
        Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IQueryable<T>> include,
        bool disableTracking = false,
        CancellationToken cancellationToken = default)
    => await _repo.ReadRecordWithIncludesAsync(
        predicate,
        include,
        disableTracking,
        cancellationToken);

    public virtual async Task<List<T>> DeleteRange(List<Guid> ids)
    {
        return await ExecuteAllAsync(() => _repo.DeleteRangeAsync(ids));
    }

    public async Task<bool> CheckIdsExistAsync(IEnumerable<Guid> ids)
    {
        return await _repo.CheckIdsExistAsync(ids);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // Dispose managed resources
                _repo.DbContext?.Dispose();
            }
            _disposed = true;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (!_disposed)
        {
            if (_repo.DbContext is IAsyncDisposable asyncDbContext)
            {
                await asyncDbContext.DisposeAsync();
            }
            else
            {
                _repo.DbContext?.DisposeAsync();
            }
            _disposed = true;
        }

        GC.SuppressFinalize(this);
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    ~BaseUnitOfWork()
    {
        Dispose(false);
    }
}