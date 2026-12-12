using System.Linq.Expressions;
using HireMe.Domains.Entities.Base;

namespace HireMe.Domains.Repositories;

public interface IRepository<T> where T : BaseEntity
{
    Task<IEnumerable<T>> GetAll(string includeProperties, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsNoTracking(string includeProperties, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetMany(
        Expression<Func<T, bool>> predicate,
        string includeProperties,
        bool getArchivedRecord = false,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetManyAsNoTracking(
        Expression<Func<T, bool>> predicate,
        string includeProperties,
        bool getArchivedRecord = false,
        CancellationToken cancellationToken = default);
    IQueryable<T> GetManyAsQueryable(
        Expression<Func<T, bool>>? predicate,
        string includeProperties,
        bool getArchivedRecord = false);
    IQueryable<T> GetManyAsQueryableAsNoTracking(
        Expression<Func<T, bool>>? predicate,
        string includeProperties,
        bool getArchivedRecord = false);
    Task<T?> GetByID(long id, CancellationToken cancellationToken = default);
    Task<T?> GetByIDAsNoTracking(long id, CancellationToken cancellationToken = default);
    Task<T?> GetByID(long id, string includeProperties, CancellationToken cancellationToken = default);
    Task<T?> GetByIDAsNoTracking(long id, string includeProperties, CancellationToken cancellationToken = default);
    Task<T?> GetOneByFilter(
        Expression<Func<T, bool>> predicate,
        string includeProperties,
        CancellationToken cancellationToken = default);
    Task<T?> GetOneByFilterAsNoTracking(
        Expression<Func<T, bool>> predicate,
        string includeProperties,
        CancellationToken cancellationToken = default);
    Task<T> Create(T entity, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> BulkCreate(T[] entities, CancellationToken cancellationToken = default);
    Task<T> Update(T entity, CancellationToken cancellationToken = default);
    Task<int> BulkUpdate(T[] entities, CancellationToken cancellationToken = default);
    Task Delete(T entity, bool isSoftDelete = true, CancellationToken cancellationToken = default);
    Task<int> Count(
        Expression<Func<T, bool>> predicate,
        bool countArchivedRecords,
        CancellationToken cancellationToken = default);
    Task<bool> Any(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    Task<int> Commit(CancellationToken cancellationToken = default);
}