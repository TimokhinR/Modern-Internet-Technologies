using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using EcoMonitor.Core1.Interfaces;

namespace EcoMonitor.Core1.Repositories;

public class BaseSqlServerRepository<TDbContext> : IRepository
    where TDbContext : DbContext
{
    protected TDbContext Db { get; set; }

    public BaseSqlServerRepository(TDbContext db)
    {
        Db = db;
    }

    public IQueryable<T> All<T>() where T : class
    {
        return Db.Set<T>();
    }

    public IQueryable<T> ReadAll<T>() where T : class
    {
        return All<T>().AsNoTracking();
    }

    public IQueryable<T> ReadWhere<T>(
        Expression<Func<T, bool>> expression) where T : class
    {
        return ReadAll<T>().Where(expression);
    }

    public async Task<T?> FirstOrDefaultAsync<T>(
        Expression<Func<T, bool>> expression) where T : class
    {
        return await All<T>().FirstOrDefaultAsync(expression);
    }

    public async Task<T?> SingleAsync<T>(
        Expression<Func<T, bool>> expression) where T : class
    {
        return await All<T>().SingleOrDefaultAsync(expression);
    }

    public async Task<T?> ReadSingleAsync<T>(
        Expression<Func<T, bool>> expression) where T : class
    {
        return await ReadAll<T>().SingleOrDefaultAsync(expression);
    }

    public async Task<int> AddAsync<T>(T item) where T : class
    {
        await Db.Set<T>().AddAsync(item);
        return await Db.SaveChangesAsync();
    }

    public async Task<int> UpdateAsync<T>(T item) where T : class
    {
        var entry = Db.Entry(item);

        var key = entry.Metadata.FindPrimaryKey()
            ?? throw new InvalidOperationException(
                "Primary key not found.");

        var keyValues = key.Properties
            .Select(p => entry.Property(p.Name).CurrentValue)
            .ToArray();

        var existing = await Db.Set<T>().FindAsync(keyValues);

        if (existing == null)
            return 0;

        Db.Entry(existing).CurrentValues.SetValues(item);

        return await Db.SaveChangesAsync();
    }

    public async Task<int> RemoveAsync<T>(T item) where T : class
    {
        Db.Set<T>().Remove(item);
        return await Db.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync<T>(
        Expression<Func<T, bool>> expression) where T : class
    {
        return await All<T>().AnyAsync(expression);
    }
}