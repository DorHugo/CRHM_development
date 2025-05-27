using System.Linq.Expressions;
using BurgerPanelDAL.DBContext_package;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.GenericRepository;

public abstract class BaseRepository<TEntity>(BurgerPanelDbContext context) : IRepository<TEntity>
    where TEntity : class
{
    protected readonly BurgerPanelDbContext Context = context;
    protected readonly DbSet<TEntity> DbSet = context.Set<TEntity>();

    /// <summary>
    ///     Deletes the entity by its id. The type of entity is specified by the entity given
    /// </summary>
    /// <param name="id"></param>
    /// <returns>Whether the delete operation succeeded or not</returns>
    public async Task<bool> DeleteByIdAsync(Guid id)
    {
        var entity = await DbSet.FindAsync(id);
        if (entity == null) return false;
        DbSet.Remove(entity);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Reads the entity by ID
    /// </summary>
    /// <param name="id"></param>
    /// <returns>An Entity (nullable)</returns>
    public async Task<TEntity?> ReadByIdAsync(Guid id)
    {
        return await DbSet.FindAsync(id);
    }

    /// <summary>
    ///     Creates a new entity
    /// </summary>
    /// <param name="entity"></param>
    /// <returns>The newly created entity</returns>
    public async Task<TEntity> CreateAsync(TEntity entity)
    {
        var addedEntity = await DbSet.AddAsync(entity);
        await Context.SaveChangesAsync();
        return addedEntity.Entity;
    }

    /// <summary>
    ///     Updates an existing entity
    /// </summary>
    /// <param name="entity"></param>
    /// <returns>Whether the updated succeeded</returns>
    public async Task<bool> UpdateAsync(TEntity entity)
    {
        DbSet.Update(entity);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Deletes an entity
    /// </summary>
    /// <param name="entity"></param>
    /// <returns>Whether the delete succeeded</returns>
    public async Task<bool> DeleteAsync(TEntity entity)
    {
        DbSet.Remove(entity);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Reads all entities as an async enumerable
    /// </summary>
    /// <returns>An IAsyncEnumerable of Entity</returns>
    public async IAsyncEnumerable<TEntity> ReadAllAsync()
    {
        await foreach (var tEntity in Context.Set<TEntity>().AsAsyncEnumerable()) yield return tEntity;
    }

    /// <summary>
    ///     Reads the entities that meet the given predicate
    /// </summary>
    /// <param name="predicate"></param>
    /// <returns>An IEnumerable of Entity</returns>
    public async Task<IEnumerable<TEntity>> ReadAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await DbSet.Where(predicate).ToListAsync();
    }

    /// <summary>
    ///     Creates group of entities through a bulk insert
    /// </summary>
    /// <param name="items"></param>
    public async Task CreateBatchAsync(IEnumerable<TEntity> items)
    {
        var isPostgres = Context.Database.IsNpgsql();
        var batchSize = isPostgres ? 2000 : 500;
        await Context.BulkInsertAsync(items, options => { options.BatchSize = batchSize; });
        await Context.BulkSaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}