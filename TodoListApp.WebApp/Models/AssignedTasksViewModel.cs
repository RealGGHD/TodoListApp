using TodoListApp.WebApp.Data.Repositories;
using TodoListApp.WebApp.Services.Models;

namespace TodoListApp.WebApp.Models;

/// <summary>
/// The data for the page that shows the tasks assigned to the current user.
/// </summary>
public class AssignedTasksViewModel
{
    /// <summary>
    /// Gets or sets which tasks are shown by their status.
    /// </summary>
    public TaskStatusFilter Status { get; set; }

    /// <summary>
    /// Gets or sets the task property the tasks are sorted by.
    /// </summary>
    public TaskSortField SortBy { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the tasks are sorted in descending order.
    /// </summary>
    public bool Descending { get; set; }

    /// <summary>
    /// Gets or sets the tasks assigned to the current user.
    /// </summary>
    public IReadOnlyList<TodoTaskModel> Tasks { get; set; } = Array.Empty<TodoTaskModel>();

    /// <summary>
    /// Gets the text to show for a status filter.
    /// </summary>
    /// <param name="filter">The status filter.</param>
    /// <returns>The filter name.</returns>
    public static string GetFilterName(TaskStatusFilter filter)
    {
        return filter switch
        {
            TaskStatusFilter.Active => "Active",
            TaskStatusFilter.NotStarted => "Not Started",
            TaskStatusFilter.InProgress => "In Progress",
            TaskStatusFilter.Completed => "Completed",
            TaskStatusFilter.All => "All",
            _ => filter.ToString(),
        };
    }
}
