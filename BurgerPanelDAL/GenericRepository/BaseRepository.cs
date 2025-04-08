using System.Linq.Expressions;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Recruitment;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.GenericRepository;

public abstract class BaseRepository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly BurgerPanelDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    protected BaseRepository(BurgerPanelDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public async Task<TEntity> ReadByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id) ?? throw new KeyNotFoundException();
    }

    public async Task<TEntity> CreateAsync(TEntity entity)
    {
        var addedEntity = await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return addedEntity.Entity;
    }

    public async Task<bool> UpdateAsync(TEntity entity)
    {
        _dbSet.Update(entity);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(TEntity entity)
    {
        _dbSet.Remove(entity);
        return await _context.SaveChangesAsync() > 0;
    }

    public async IAsyncEnumerable<TEntity> ReadAllAsync()
    {
        await foreach (var tEntity in _context.Set<TEntity>().AsAsyncEnumerable()) yield return tEntity;
    }

    public async Task<IEnumerable<TEntity>> ReadAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await _dbSet.Where(predicate).ToListAsync();
    }

    public async Task CreateBatchAsync(IEnumerable<TEntity> items)
    {
        var isPostgres = _context.Database.IsNpgsql();
        var batchSize = isPostgres ? 2000 : 500;
        await _context.BulkInsertAsync(items, options => { options.BatchSize = batchSize; });
        await _context.BulkSaveChangesAsync();
        _context.ChangeTracker.Clear();
    }
}