using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TaskManager.Infrastructure.Services;

namespace TaskManager.Infrastructure.Data;

public sealed class TaskManagerDbContextFactory : IDesignTimeDbContextFactory<TaskManagerDbContext>
{
    public TaskManagerDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<TaskManagerDbContext>()
            .UseNpgsql(TaskSettings.Load(args).ConnectionString).Options);
}
