using System.Linq.Expressions;

namespace BurgerPanelBL.GenericManager;

public interface IManager<TEntity> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(Guid id);
    Task<TEntity> AddAsync(Action<TEntity> buildEntity);
    Task<bool> ChangeAsync(TEntity entity);
    Task<bool> RemoveAsync(TEntity entity);
    IAsyncEnumerable<TEntity> GetAllAsync();
    Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate);
    Task AddBatchAsync(IEnumerable<TEntity> entities);
}