using System.Linq.Expressions;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.GenericRepository;

public interface IRepository<TEntity> where TEntity : class
{
    Task<bool> DeleteByIdAsync(Guid id);
    Task<TEntity> ReadByIdAsync(Guid id);
    Task<TEntity> CreateAsync(TEntity entity);
    Task<bool> UpdateAsync(TEntity entity);
    Task<bool> DeleteAsync(TEntity entity);
    IAsyncEnumerable<TEntity> ReadAllAsync();
    Task<IEnumerable<TEntity>> ReadAsync(Expression<Func<TEntity, bool>> predicate);
    Task CreateBatchAsync(IEnumerable<TEntity> items);
}