using TaskManager.Domain.Models;

namespace TaskManager.Domain.Repositories;

public interface ITaskRepository
{
    Task<ICollection<TaskItem>> ListAsync();
    
    Task AddAsync(TaskItem item);
    
    Task SetCompletedAsync(Guid id, bool value);
    
    Task DeleteAsync(Guid id);
}
