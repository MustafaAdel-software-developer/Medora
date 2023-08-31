namespace MedExchange.Common.Contracts.UnitOfWorks
{
    public interface IBaseUnitOfWork<T> : IDisposable

          where T : BaseEntity
    {
        Task<List<T>> ReadAsync();

        Task<int> GetCountAsync();

        IQueryable<T> ReadUntrackedEntities();

        Task<T> ReadByIdAsync(Guid Id);

        Task<bool> CheckIdsExistAsync(IEnumerable<Guid> ids);

        Task<List<T>> ReadRecordsByExpressionAsync(Expression<Func<T, bool>> expression);

        Task<T> ReadRecordByExpressionAsync(Expression<Func<T, bool>> expression);

        Task<T> ReadRecordWithIgnoreQueryFilterByExpressionAsync(Expression<Func<T, bool>> expression);

        Task<T> ReadRecordByExpressionAsyncTracked(Expression<Func<T, bool>> expression);

        Task<T> CreateAsync(T entity);

        Task<T> UpdateAsync(T entity);

        Task<T> DeleteAsync(Guid id);

        Task<List<T>> DeleteRange(List<Guid> ids);

        Task<T> ExecuteAsync(Func<Task<T>> func);

        Task<bool> IsRecordExistByExpressionAsync(Expression<Func<T, bool>> expression);

        Task<bool> DeleteRecordByExpression(Expression<Func<T, bool>> expression);

        Task<List<T>> AddRangeAsync(IEnumerable<T> entities);

        Task<List<T>> UpdateRangeAsync(IEnumerable<T> entities);

        Task<TResult> GetSelectedColumnsByCondition<TResult>(Expression<Func<T, bool>> condition, Expression<Func<T, TResult>> selector);

        Task<List<TResult>> GetSelectedColumnsByConditionToListAsync<TResult>(
            Expression<Func<T, bool>> condition,
            Expression<Func<T, TResult>> selector);

        Task<int> GetCountForFilterQuery(SieveModel sieveModel, ISieveProcessor sieveProcessor);

        Task<T?> ReadRecordWithIncludesAsync(
        Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IQueryable<T>> include,
        bool disableTracking = false,
        CancellationToken cancellationToken = default);
    }
}