using System.Collections.ObjectModel;
using Microsoft.Extensions.Logging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManager.Desktop.Models;
using TaskManager.Domain.Models;
using TaskManager.Domain.Repositories;

namespace TaskManager.Desktop.ViewModels;

public sealed partial class MainViewModel(ITaskRepository repository, ILogger<MainViewModel> logger) : ObservableObject
{
    public ObservableCollection<TaskRow> Rows { get; } = [];

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasTitleError))]
    private string _titleError = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string _error = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanEdit))]
    private bool _busy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanEdit))]
    private bool _ready;

    public bool CanEdit => Ready && !Busy;
    
    public bool HasError => !string.IsNullOrEmpty(Error);
    
    public bool HasTitleError => !string.IsNullOrEmpty(TitleError);
    
    public string Summary
    {
        get
        {
            var completed = Rows.Count(row => row.Done);
            var active = Rows.Count - completed;
            return $"В работе: {active}    Выполнено: {completed}";
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        if (Busy)
        {
            return;
        }

        await ExecuteAsync(async () =>
        {
            var tasks = await repository.ListAsync();

            Rows.Clear();
            foreach (var task in tasks)
            {
                Rows.Add(new TaskRow(task));
            }

            Ready = true;
        });
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        if (!CanEdit)
        {
            return;
        }

        TaskItem task;
        
        try
        {
            task = new TaskItem(Title);
        }
        catch (TaskValidationException ex)
        {
            TitleError = ex.Message;
            return;
        }

        await ExecuteAsync(async () =>
        {
            await repository.AddAsync(task);
            Rows.Insert(0, new TaskRow(task));
            Title = string.Empty;
        });
    }

    [RelayCommand]
    private async Task ToggleAsync(TaskRow row)
    {
        if (!CanEdit || row is null)
        {
            return;
        }

        var previousDone = row.Done;

        StartOperation();

        try
        {
            row.Done = !previousDone;
            await repository.SetCompletedAsync(row.Id, row.Done);
            OnPropertyChanged(nameof(Summary));
        }
        catch (TaskRepositoryException ex)
        {
            row.Done = previousDone;
            ReportError(ex);
        }
        finally
        {
            Busy = false;
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(TaskRow row)
    {
        if (!CanEdit || row is null)
        {
            return;
        }

        await ExecuteAsync(async () =>
        {
            await repository.DeleteAsync(row.Id);
            Rows.Remove(row);
        });
    }

    partial void OnTitleChanged(string value)
    {
        if (HasTitleError)
        {
            TitleError = TaskItem.GetTitleError(value);
        }
    }

    [RelayCommand]
    private void DismissTitleError()
    {
        TitleError = string.Empty;
    }

    private void StartOperation()
    {
        Busy = true;
        Error = string.Empty;
    }

    private async Task ExecuteAsync(Func<Task> operation)
    {
        StartOperation();

        try
        {
            await operation();
            OnPropertyChanged(nameof(Summary));
        }
        catch (TaskRepositoryException ex)
        {
            ReportError(ex);
        }
        finally
        {
            Busy = false;
        }
    }

    private void ReportError(TaskRepositoryException ex)
    {
        logger.LogError(ex, "Ошибка при работе co списком задач");

        Error = ex.Error switch
        {
            RepositoryError.NotFound => "Задача больше недоступна. Обновите список.",
            RepositoryError.ReadFailed => "Не удалось загрузить задачи. Попробуйте обновить список.",
            RepositoryError.SaveFailed => "Не удалось сохранить изменения. Обновите список и повторите попытку.",
            _ => "Не удалось выполнить операцию с задачами."
        };
    }
}
