using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Models;
using TaskManager.Domain.Repositories;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

public sealed class TaskRepository(IDbContextFactory<TaskManagerDbContext> factory) : ITaskRepository
{
    public Task<ICollection<TaskItem>> ListAsync()
    {
        return ExecuteAsync<ICollection<TaskItem>>(RepositoryError.ReadFailed, async db =>
        {
            return await db.Set<TaskItem>().AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ThenBy(x => x.Id)
                .ToListAsync();
        });
    }

    public Task AddAsync(TaskItem item)
    {
        return ExecuteAsync(RepositoryError.SaveFailed, async db =>
        {
            db.Add(item);
            return await db.SaveChangesAsync();
        });
    }

    public Task SetCompletedAsync(Guid id, bool value)
    {
        return ChangeAsync(id, x => x.SetCompleted(value));
    }

    public Task DeleteAsync(Guid id)
    {
        return ChangeAsync(id, x => x.Delete());
    }

    private Task ChangeAsync(Guid id, Action<TaskItem> change)
    {
        return ExecuteAsync(RepositoryError.SaveFailed, async db =>
        {
            var item = await db.Set<TaskItem>().SingleOrDefaultAsync(x => x.Id == id);
            if (item == null)
            {
                throw new TaskRepositoryException(RepositoryError.NotFound);
            }

            change(item);
            return await db.SaveChangesAsync();
        });
    }

    private async Task<T> ExecuteAsync<T>(
        RepositoryError error,
        Func<TaskManagerDbContext, Task<T>> operation)
    {
        try
        {
            await using var db = await factory.CreateDbContextAsync();
            return await operation(db);
        }
        catch (Exception ex) when (ex is DbException or DbUpdateException or TimeoutException
            || ex is InvalidOperationException { InnerException: DbException or TimeoutException })
        {
            throw new TaskRepositoryException(error, ex);
        }
    }
}
