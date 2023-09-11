namespace MedExchange.DAL.Contracts.Repositories
{
    public interface IBaseRepository<T>
        where T : BaseEntity
    {
        ApplicationDbContext DbContext { get; }

        IQueryable<T> GetUntrackedEntities();

        Task<List<T>> GetAllAsync();
        Task<int> GetCountAsync();
        Task<T> GetByIdAsync(Guid? id);
        Task<bool> CheckIdsExistAsync(IEnumerable<Guid> ids);
        Task<List<T>> GetRecordsByExpressionAsync(Expression<Func<T, bool>> expression);

        Task<T> GetRecordByExpressionAsync(Expression<Func<T, bool>> expression);
        Task<T> GetRecordWithIgnoreQueryFilterByExpressionAsync(Expression<Func<T, bool>> expression);

        Task<T> GetRecordByExpressionAsyncTracked(Expression<Func<T, bool>> expression);

        Task<T> AddAsync(T entity);

        Task<T> EditAsync(T entity);

        Task<List<T>> EditRangeAsync(IEnumerable<T> entities);

        Task<T> DeleteAsync(Guid id);
        Task<bool> IsRecordExistByExpression(Expression<Func<T, bool>> expression);

        Task<List<T>> DeleteRecordByExpressionAsync(Expression<Func<T, bool>> expression);
        Task<List<T>> DeleteRangeAsync(List<Guid> Ids);

        Task<List<T>> AddRangeAsync(IEnumerable<T> entities);

        Task<TResult> GetSelectedColumnsByConditionAsync<TResult>(
         Expression<Func<T, bool>> condition,
         Expression<Func<T, TResult>> selector);

        Task<List<TResult>> GetSelectedColumnsByConditionToListAsync<TResult>(
            Expression<Func<T, bool>> condition,
            Expression<Func<T, TResult>> selector);

        Task<int> GetCountForFilterQuery(SieveModel sieveModel,ISieveProcessor sieveProcessor);

        Task<T?> ReadRecordWithIncludesAsync(
            Expression<Func<T, bool>> predicate,
            Func<IQueryable<T>, IQueryable<T>> include,
            bool disableTracking = false,
            CancellationToken cancellationToken = default);
    }
}