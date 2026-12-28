using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Domain.Repositories;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Infrastructure.Services;

public static class Database
{
    public static void SetupDatabase(this IServiceCollection services, string connectionString)
    {
        services.AddDbContextFactory<TaskManagerDbContext>(o => o.UseNpgsql(connectionString));
        services.AddSingleton<ITaskRepository, TaskRepository>();
    }
}
