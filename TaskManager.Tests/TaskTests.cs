using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using TaskManager.Desktop.ViewModels;
using TaskManager.Domain.Models;
using TaskManager.Domain.Repositories;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Services;
using Xunit;

namespace TaskManager.Tests;

public class TaskTests
{
    [Fact]
    public async Task EmptyTitleNotSaveTask()
    {
        var repository = new TestRepository();
        var vm = new MainViewModel(repository, NullLogger<MainViewModel>.Instance);
        await vm.RefreshCommand.ExecuteAsync(null);
        Assert.True(vm.Ready);

        vm.Title = string.Empty;
        await vm.AddCommand.ExecuteAsync(null);

        Assert.True(vm.HasTitleError);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task AddTaskInRepository()
    {
        var settings = TaskSettings.Read("Testing");
        var schema = "test_" + Guid.NewGuid().ToString("N");
        var builder = new NpgsqlConnectionStringBuilder(settings.ConnectionString) { SearchPath = schema };
        var services = new ServiceCollection();

        services.SetupDatabase(builder.ConnectionString);

        await using var provider = services.BuildServiceProvider(validateScopes: true);

        var factory = provider.GetRequiredService<IDbContextFactory<TaskManagerDbContext>>();
        var repository = provider.GetRequiredService<ITaskRepository>();

        await using var db = await factory.CreateDbContextAsync();

        await db.Database.ExecuteSqlRawAsync("CREATE SCHEMA " + schema);
        try
        {
            await db.GetService<IRelationalDatabaseCreator>().CreateTablesAsync();
            var item = new TaskItem("Новая крутая задача");
            await repository.AddAsync(item);

            var saved = Assert.Single(await repository.ListAsync());
            Assert.Equal(item.Id, saved.Id);
            Assert.Equal('7', saved.Id.ToString("D")[14]);
            Assert.Equal(item.Title, saved.Title);
        }
        finally
        {
            await db.Database.ExecuteSqlRawAsync("DROP SCHEMA " + schema + " CASCADE");
        }
    }

    private sealed class TestRepository : ITaskRepository
    {
        public List<TaskItem> Items { get; } = [];
        
        public Task<ICollection<TaskItem>> ListAsync() => 
            Task.FromResult<ICollection<TaskItem>>(Items);
        
        public Task AddAsync(TaskItem item)
        {
            Items.Add(item);
            return Task.CompletedTask;
        }
        
        public Task SetCompletedAsync(Guid id, bool value) => 
            throw new NotSupportedException();
        
        public Task DeleteAsync(Guid id) => 
            throw new NotSupportedException();
    }
}
