namespace TaskManager.Domain.Models;

public sealed class TaskValidationException : Exception
{
    public TaskValidationException(string message) : base(message) { }
}
