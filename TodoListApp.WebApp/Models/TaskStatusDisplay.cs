using Microsoft.AspNetCore.Mvc.Rendering;
using TodoListApp.WebApp.Data.Entities;

namespace TodoListApp.WebApp.Models;

/// <summary>
/// Provides the text and styles used to show task statuses in the views.
/// </summary>
public static class TaskStatusDisplay
{
    /// <summary>
    /// Gets all task statuses in their natural order.
    /// </summary>
    public static IReadOnlyList<TodoTaskStatus> All { get; } = new[] { TodoTaskStatus.NotStarted, TodoTaskStatus.InProgress, TodoTaskStatus.Completed };

    /// <summary>
    /// Gets the text to show for a task status.
    /// </summary>
    /// <param name="status">The task status.</param>
    /// <returns>The status name, such as "Not Started".</returns>
    public static string GetName(TodoTaskStatus status)
    {
        return status switch
        {
            TodoTaskStatus.NotStarted => "Not Started",
            TodoTaskStatus.InProgress => "In Progress",
            TodoTaskStatus.Completed => "Completed",
            _ => status.ToString(),
        };
    }

    /// <summary>
    /// Gets the CSS class of the badge that shows a task status.
    /// </summary>
    /// <param name="status">The task status.</param>
    /// <returns>The CSS class name.</returns>
    public static string GetCssClass(TodoTaskStatus status)
    {
        return status switch
        {
            TodoTaskStatus.NotStarted => "status-not-started",
            TodoTaskStatus.InProgress => "status-in-progress",
            TodoTaskStatus.Completed => "status-completed",
            _ => string.Empty,
        };
    }

    /// <summary>
    /// Creates the options of a status drop-down list.
    /// </summary>
    /// <param name="selected">The status to select.</param>
    /// <returns>The drop-down list options.</returns>
    public static IReadOnlyList<SelectListItem> GetOptions(TodoTaskStatus selected)
    {
        return All.Select(s => new SelectListItem(GetName(s), s.ToString(), s == selected)).ToList();
    }
}
