using System.Linq.Expressions;

namespace BurgerPanelDAL;

public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity> ReadByIdAsync(Guid id);
    Task<TEntity> CreateAsync(TEntity entity);
    Task UpdateAsync(TEntity entity);
    Task DeleteAsync(TEntity entity);
    Task<IEnumerable<TEntity>> ReadAllAsync();
    Task<IEnumerable<TEntity>> ReadAsync(Expression<Func<TEntity, bool>> predicate);
}