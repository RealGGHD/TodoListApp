namespace TodoListApp.WebApp.Data.Entities;

/// <summary>
/// Describes the current state of a task.
/// </summary>
public enum TodoTaskStatus
{
    /// <summary>
    /// The task has not been started yet.
    /// </summary>
    NotStarted = 0,

    /// <summary>
    /// The task is in progress.
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// The task is completed.
    /// </summary>
    Completed = 2,
}
