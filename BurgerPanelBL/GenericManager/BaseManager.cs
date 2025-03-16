using System.Linq.Expressions;
using BurgerPanelDAL.GenericRepository;

namespace BurgerPanelBL.GenericManager;

public class BaseManager<TEntity, TRepository> : IManager<TEntity>
    where TEntity : class where TRepository : IRepository<TEntity>
{
    protected readonly TRepository Repository;

    protected BaseManager(TRepository repository)
    {
        Repository = repository;
    }

    public Task<TEntity> GetByIdAsync(Guid id)
    {
        return Repository.ReadByIdAsync(id);
    }

    public async Task<TEntity> AddAsync(TEntity entity)
    {
        return await Repository.CreateAsync(entity);
    }

    public async Task<bool> ChangeAsync(TEntity entity)
    {
        return await Repository.UpdateAsync(entity);
    }

    public async Task<bool> RemoveAsync(TEntity entity)
    {
        return await Repository.DeleteAsync(entity);
    }

    public async IAsyncEnumerable<TEntity> GetAllAsync()
    {
        await foreach (var tEntity in Repository.ReadAllAsync()) yield return tEntity;
    }

    public async Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await Repository.ReadAsync(predicate);
    }
}