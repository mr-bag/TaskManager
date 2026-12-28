namespace TaskManager.Infrastructure.Services;

public sealed class TaskConfigurationException : Exception
{
    public TaskConfigurationException(string message) : base(message) { }
}
