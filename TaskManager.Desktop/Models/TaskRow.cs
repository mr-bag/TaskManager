using CommunityToolkit.Mvvm.ComponentModel;
using TaskManager.Domain.Models;

namespace TaskManager.Desktop.Models;

public sealed partial class TaskRow : ObservableObject
{
    public Guid Id { get; }

    public string Title { get; }

    public string Created { get; }

    [ObservableProperty]
    private bool _done;

    public TaskRow(TaskItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        Id = item.Id;
        Title = item.Title;
        Done = item.IsCompleted;
        Created = item.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
    }
}
