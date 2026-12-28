using TaskManager.Domain.Services;

namespace TaskManager.Domain.Models;

public sealed class TaskItem
{
    public const int TitleLimit = 100;

    public TaskItem(string title)
    {
        Title = ValidateTitle(title);
    }

    public static string ValidateTitle(string title)
    {
        var trimmedTitle = (title ?? string.Empty).Trim();
        var error = TaskTitleValidator.GetError(trimmedTitle);

        if (error.Length > 0)
        {
            throw new TaskValidationException(error);
        }

        return trimmedTitle;
    }

    public static string GetTitleError(string title)
    {
        return TaskTitleValidator.GetError((title ?? string.Empty).Trim());
    }

    public Guid Id { get; private set; } = Medo.Uuid7.NewGuid();

    public string Title { get; private set; }

    public bool IsCompleted { get; private set; }

    public bool IsDeleted { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public void SetCompleted(bool value) => 
        IsCompleted = value;

    public void Delete() => 
        IsDeleted = true;
}
