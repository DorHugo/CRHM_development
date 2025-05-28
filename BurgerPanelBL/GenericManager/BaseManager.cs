using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using BurgerPanelDAL.GenericRepository;

namespace BurgerPanelBL.GenericManager;

public abstract class BaseManager<TEntity, TRepository>(TRepository repository)
    where TEntity : class, new()
    where TRepository : IRepository<TEntity>
{
    protected readonly TRepository Repository = repository;

    /// <summary>
    ///     Gets an entity by its id (type of guid)
    /// </summary>
    /// <param name="id"></param>
    /// <returns>The entity (nullable)</returns>
    public Task<TEntity?> GetByIdAsync(Guid id)
    {
        return Repository.ReadByIdAsync(id);
    }

    /// <summary>
    ///     Adds a new entity to the database
    /// </summary>
    /// <param name="buildEntity"></param>
    /// <returns>The newly added entity</returns>
    public async Task<TEntity> AddAsync(Action<TEntity> buildEntity)
    {
        var entity = new TEntity();
        buildEntity(entity);
        ValidateModel(entity);
        return await Repository.CreateAsync(entity);
    }

    /// <summary>
    ///     Updates an existing entity
    /// </summary>
    /// <param name="entity"></param>
    /// <returns>Whether the update succeeded or not</returns>
    public async Task<bool> ChangeAsync(TEntity entity)
    {
        ValidateModel(entity);
        return await Repository.UpdateAsync(entity);
    }

    /// <summary>
    ///     Removes an entity from the database
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task<bool> RemoveAsync(TEntity entity)
    {
        return await Repository.DeleteAsync(entity);
    }

    /// <summary>
    ///     Returns all entities in an IAsyncEnumerable
    /// </summary>
    /// <returns>All TEntities in an IAsyncEnumerable</returns>
    public async IAsyncEnumerable<TEntity> GetAllAsync()
    {
        await foreach (var tEntity in Repository.ReadAllAsync()) yield return tEntity;
    }

    /// <summary>
    ///     Gets all entities that meet a certain predicate
    /// </summary>
    /// <param name="predicate"></param>
    /// <returns>An IEnumerable of TEntity</returns>
    public async Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await Repository.ReadAsync(predicate);
    }

    /// <summary>
    ///     Adds a batch of entities in the database
    /// </summary>
    /// <param name="entities"></param>
    public async Task AddBatchAsync(IEnumerable<TEntity> entities)
    {
        await Repository.CreateBatchAsync(entities);
    }

    private static void ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(model);
        if (!Validator.TryValidateObject(model, context, validationResults, true))
            throw new ValidationException("Validation failed for the following properties: " +
                                          string.Join(", ", validationResults));
    }
}