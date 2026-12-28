namespace TaskManager.Domain.Repositories;

public sealed class TaskRepositoryException : Exception
{
    public RepositoryError Error { get; }

    public TaskRepositoryException(RepositoryError error, Exception innerException = null)
        : base(error.ToString(), innerException)
    {
        Error = error;
    }
}
