using System.Linq.Expressions;

namespace BurgerPanelBL.GenericManager;

public class BaseManager<TEntity> : IManager<TEntity> where TEntity : class
{
    protected readonly BaseRepository<TEntity> _repository;

    protected BaseManager(BaseRepository<TEntity> repository)
    {
        _repository = repository;
    }

    public Task<TEntity> GetByIdAsync(Guid id)
    {
        return _repository.ReadByIdAsync(id);
    }

    public async Task<TEntity> AddAsync(TEntity entity)
    {
        return await _repository.CreateAsync(entity);
    }

    public async Task<bool> ChangeAsync(TEntity entity)
    {
        return await _repository.UpdateAsync(entity);
    }

    public async Task<bool> RemoveAsync(TEntity entity)
    {
        return await _repository.DeleteAsync(entity);
    }

    public async IAsyncEnumerable<TEntity> GetAllAsync()
    {
        await foreach (var tEntity in _repository.ReadAllAsync()) yield return tEntity;
    }

    public async Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await _repository.ReadAsync(predicate);
    }
}