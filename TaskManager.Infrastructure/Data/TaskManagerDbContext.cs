using Microsoft.EntityFrameworkCore;
using TaskManager.Infrastructure.Data.Configurations;

namespace TaskManager.Infrastructure.Data;

public sealed class TaskManagerDbContext(DbContextOptions<TaskManagerDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder) =>
        builder.ApplyConfiguration(new TaskConfiguration());
}
