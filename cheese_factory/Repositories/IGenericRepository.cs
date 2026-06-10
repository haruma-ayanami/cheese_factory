using System.Linq.Expressions;

namespace cheese_factory.Repositories;

public interface IGenericRepository<TEntity> where TEntity : class
{
    IQueryable<TEntity> Query();
    Task<List<TEntity>> GetAllAsync();
    Task<TEntity?> GetByIdAsync(params object[] keyValues);
    Task AddAsync(TEntity entity);
    Task<bool> UpdateAsync(TEntity entity);
    Task<bool> DeleteAsync(TEntity entity);
    Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);
}
