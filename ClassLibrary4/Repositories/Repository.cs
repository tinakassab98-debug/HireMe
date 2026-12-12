using System.Linq.Expressions;
using HireMe.Domains.Entities.Base;
using HireMe.Domains.Repositories;
using HireMe.MSSQL.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HireMe.MSSQL.Data.Repositories;

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAll(string includeProperties, CancellationToken cancellationToken = default)
    {
        var set = _dbSet.Where(x => !x.IsDeleted);
        return await Include(set, includeProperties).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<T>> GetAllAsNoTracking(string includeProperties, CancellationToken cancellationToken = default)
    {
        var set = _dbSet.AsNoTracking().Where(x => !x.IsDeleted);
        return await Include(set, includeProperties).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<T>> GetMany(Expression<Func<T, bool>> predicate, string includeProperties, bool getArchivedRecord = false, CancellationToken cancellationToken = default)
    {
        if (!getArchivedRecord)
            predicate = And(predicate, x => !x.IsDeleted);

        var set = _dbSet.Where(predicate);
        return await Include(set, includeProperties).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<T>> GetManyAsNoTracking(Expression<Func<T, bool>> predicate, string includeProperties, bool getArchivedRecord = false, CancellationToken cancellationToken = default)
    {
        if (!getArchivedRecord)
            predicate = And(predicate, x => !x.IsDeleted);

        var set = _dbSet.AsNoTracking().Where(predicate);
        return await Include(set, includeProperties).ToListAsync(cancellationToken);
    }

    public IQueryable<T> GetManyAsQueryable(Expression<Func<T, bool>>? predicate, string includeProperties, bool getArchivedRecord = false)
    {
        IQueryable<T> set = _dbSet;

        if (!getArchivedRecord)
            set = set.Where(x => !x.IsDeleted);

        if (predicate != null)
            set = set.Where(predicate);

        return Include(set, includeProperties);
    }

    public IQueryable<T> GetManyAsQueryableAsNoTracking(Expression<Func<T, bool>>? predicate, string includeProperties, bool getArchivedRecord = false)
    {
        IQueryable<T> set = _dbSet.AsNoTracking();

        if (!getArchivedRecord)
            set = set.Where(x => !x.IsDeleted);

        if (predicate != null)
            set = set.Where(predicate);

        return Include(set, includeProperties);
    }

    public async Task<T?> GetByID(long id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(x => x.ID == id && !x.IsDeleted).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<T?> GetByIDAsNoTracking(long id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AsNoTracking().Where(x => x.ID == id && !x.IsDeleted).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<T?> GetByID(long id, string includeProperties, CancellationToken cancellationToken = default)
    {
        var set = _dbSet.Where(x => x.ID == id && !x.IsDeleted);
        return await Include(set, includeProperties).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<T?> GetByIDAsNoTracking(long id, string includeProperties, CancellationToken cancellationToken = default)
    {
        var set = _dbSet.AsNoTracking().Where(x => x.ID == id && !x.IsDeleted);
        return await Include(set, includeProperties).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<T?> GetOneByFilter(Expression<Func<T, bool>> predicate, string includeProperties, CancellationToken cancellationToken = default)
    {
        var set = _dbSet.Where(x => !x.IsDeleted).Where(predicate);
        return await Include(set, includeProperties).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<T?> GetOneByFilterAsNoTracking(Expression<Func<T, bool>> predicate, string includeProperties, CancellationToken cancellationToken = default)
    {
        var set = _dbSet.AsNoTracking().Where(x => !x.IsDeleted).Where(predicate);
        return await Include(set, includeProperties).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<T> Create(T entity, CancellationToken cancellationToken = default)
    {
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.IsDeleted = false;
        var result = await _dbSet.AddAsync(entity, cancellationToken);
        return result.Entity;
    }

    public async Task<IEnumerable<T>> BulkCreate(T[] entities, CancellationToken cancellationToken = default)
    {
        if (entities == null || entities.Length == 0)
            return Enumerable.Empty<T>();

        var now = DateTimeOffset.UtcNow;
        foreach (var entity in entities)
        {
            entity.CreatedAt = now;
            entity.IsDeleted = false;
        }

        await _dbSet.AddRangeAsync(entities, cancellationToken);
        return entities;
    }

    public Task<T> Update(T entity, CancellationToken cancellationToken = default)
    {
        if (_context.Entry(entity).State == EntityState.Detached)
            _dbSet.Attach(entity);

        _context.Entry(entity).State = EntityState.Modified;
        return Task.FromResult(entity);
    }

    public Task<int> BulkUpdate(T[] entities, CancellationToken cancellationToken = default)
    {
        if (entities == null || entities.Length == 0)
            return Task.FromResult(0);

        const int batchSize = 1000;

        for (int i = 0; i < entities.Length; i += batchSize)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var batch = entities.Skip(i).Take(batchSize).ToArray();
            _dbSet.UpdateRange(batch);
        }

        return Task.FromResult(entities.Length);
    }

    public async Task Delete(T entity, bool isSoftDelete = true, CancellationToken cancellationToken = default)
    {
        if (isSoftDelete)
        {
            entity.IsDeleted = true;

            if (_context.Entry(entity).State == EntityState.Detached)
                _dbSet.Attach(entity);

            _context.Entry(entity).State = EntityState.Modified;
        }
        else
        {
            _dbSet.Remove(entity);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> Count(Expression<Func<T, bool>> predicate, bool countArchivedRecords, CancellationToken cancellationToken = default)
    {
        if (!countArchivedRecords)
            predicate = And(predicate, x => !x.IsDeleted);

        return await _dbSet.CountAsync(predicate, cancellationToken);
    }

    public async Task<bool> Any(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(predicate, cancellationToken);
    }

    public async Task<int> Commit(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    // ---------- Helpers ----------

    private static IQueryable<T> Include(IQueryable<T> set, string includeProperties)
    {
        if (string.IsNullOrWhiteSpace(includeProperties))
            return set;

        foreach (var includeProperty in includeProperties
                     .Split(',', StringSplitOptions.RemoveEmptyEntries)
                     .Select(p => p.Trim()))
        {
            set = set.Include(includeProperty);
        }

        return set;
    }

    private static Expression<Func<T, bool>> And(
        Expression<Func<T, bool>> left,
        Expression<Func<T, bool>> right)
    {
        var parameter = Expression.Parameter(typeof(T), "entity");
        var leftBody = new ParameterReplacer(left.Parameters[0], parameter).Visit(left.Body)!;
        var rightBody = new ParameterReplacer(right.Parameters[0], parameter).Visit(right.Body)!;
        return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(leftBody, rightBody), parameter);
    }

    private sealed class ParameterReplacer(ParameterExpression source, ParameterExpression target)
        : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) =>
            node == source ? target : base.VisitParameter(node);
    }
}