
using System.Linq.Expressions;

namespace HireMe.Domains.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAll(
            CancellationToken cancellationToken = default);

        Task<IEnumerable<T>> GetMany(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);

        Task<T?> GetOneByFilter(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);

        Task<T> Create(
            T entity,
            CancellationToken cancellationToken = default);

        Task<T> Update(
            T entity,
            CancellationToken cancellationToken = default);

        Task Delete(
            T entity,
            CancellationToken cancellationToken = default);

        Task<int> Count(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);

        Task<bool> Any(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);

        Task<int> Commit(
            CancellationToken cancellationToken = default);
    }
}
