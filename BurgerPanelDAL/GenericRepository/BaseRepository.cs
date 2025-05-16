using System.Linq.Expressions;
using BurgerPanelDAL.DBContext_package;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.GenericRepository;

public abstract class BaseRepository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly BurgerPanelDbContext Context;
    protected readonly DbSet<TEntity> DbSet;

    protected BaseRepository(BurgerPanelDbContext context)
    {
        Context = context;
        DbSet = context.Set<TEntity>();
    }

    public async Task<bool> DeleteByIdAsync(Guid id)
    { 
        var entity = await DbSet.FindAsync(id);
        if (entity == null) return false;
        DbSet.Remove(entity);
        return await Context.SaveChangesAsync() > 0;
    }

    public async Task<TEntity> ReadByIdAsync(Guid id)
    {
        return await DbSet.FindAsync(id) ?? throw new KeyNotFoundException();
    }

    public async Task<TEntity> CreateAsync(TEntity entity)
    {
        var addedEntity = await DbSet.AddAsync(entity);
        await Context.SaveChangesAsync();
        return addedEntity.Entity;
    }

    public async Task<bool> UpdateAsync(TEntity entity)
    {
        DbSet.Update(entity);
        return await Context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(TEntity entity)
    {
        DbSet.Remove(entity);
        return await Context.SaveChangesAsync() > 0;
    }

    public async IAsyncEnumerable<TEntity> ReadAllAsync()
    {
        await foreach (var tEntity in Context.Set<TEntity>().AsAsyncEnumerable()) yield return tEntity;
    }

    public async Task<IEnumerable<TEntity>> ReadAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await DbSet.Where(predicate).ToListAsync();
    }

    public async Task CreateBatchAsync(IEnumerable<TEntity> items)
    {
        var isPostgres = Context.Database.IsNpgsql();
        var batchSize = isPostgres ? 2000 : 500;
        await Context.BulkInsertAsync(items, options => { options.BatchSize = batchSize; });
        await Context.BulkSaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}