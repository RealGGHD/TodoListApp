namespace TodoListApp.WebApp.Data.Repositories;

/// <summary>
/// The task property to sort a list of tasks by.
/// </summary>
public enum TaskSortField
{
    /// <summary>
    /// Sort by due date; tasks without a due date go last.
    /// </summary>
    DueDate = 0,

    /// <summary>
    /// Sort by task title.
    /// </summary>
    Title = 1,
}
