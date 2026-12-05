namespace TodoListApp.WebApp.Services.Models;

/// <summary>
/// Selects which tasks to show by their status.
/// </summary>
public enum TaskStatusFilter
{
    /// <summary>
    /// Active tasks: the tasks that are not started or in progress.
    /// </summary>
    Active = 0,

    /// <summary>
    /// The tasks that are not started.
    /// </summary>
    NotStarted = 1,

    /// <summary>
    /// The tasks that are in progress.
    /// </summary>
    InProgress = 2,

    /// <summary>
    /// The completed tasks.
    /// </summary>
    Completed = 3,

    /// <summary>
    /// All tasks.
    /// </summary>
    All = 4,
}
