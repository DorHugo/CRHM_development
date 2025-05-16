using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using BurgerPanelDAL.GenericRepository;

namespace BurgerPanelBL.GenericManager;

public abstract class BaseManager<TEntity, TRepository>
    where TEntity : class, new()
    where TRepository : IRepository<TEntity>
{
    protected readonly TRepository Repository;

    public BaseManager(TRepository repository)
    {
        Repository = repository;
    }

    public Task<TEntity> GetByIdAsync(Guid id)
    {
        return Repository.ReadByIdAsync(id);
    }

    public async Task<TEntity> AddAsync(Action<TEntity> buildEntity)
    {
        var entity = new TEntity();
        buildEntity(entity);
        ValidateModel(entity);
        return await Repository.CreateAsync(entity);
    }

    public async Task<bool> ChangeAsync(TEntity entity)
    {
        ValidateModel(entity);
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

    public async Task AddBatchAsync(IEnumerable<TEntity> entities)
    {
        await Repository.CreateBatchAsync(entities);
    }

    private static void ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(model);
        if (!Validator.TryValidateObject(model, context, validationResults, true))
        {
            throw new ValidationException("Validation failed for the following properties: " +
                                          string.Join(", ", validationResults));
        }
    }
}