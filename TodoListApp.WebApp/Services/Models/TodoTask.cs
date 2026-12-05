using TodoListApp.WebApp.Data.Entities;

namespace TodoListApp.WebApp.Services.Models;

/// <summary>
/// Represents a to-do task as the application services see it.
/// </summary>
public class TodoTask
{
    /// <summary>
    /// Gets or sets the task identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the task title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the task description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the date and time (UTC) when the task was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets the date the task is due, or <see langword="null"/> if the task has no due date.
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the task status.
    /// </summary>
    public TodoTaskStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user the task is assigned to.
    /// </summary>
    public string AssigneeId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display name of the user the task is assigned to.
    /// </summary>
    public string AssigneeName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the to-do list the task belongs to.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the title of the to-do list the task belongs to.
    /// </summary>
    public string TodoListTitle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the due date has passed and the task is not completed.
    /// </summary>
    public bool IsOverdue { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the current user can edit or delete the task.
    /// </summary>
    public bool CanEdit { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the current user can change the task status.
    /// </summary>
    public bool CanChangeStatus { get; set; }

    /// <summary>
    /// Determines whether a task is overdue on a given day.
    /// </summary>
    /// <param name="dueDate">The task due date.</param>
    /// <param name="status">The task status.</param>
    /// <param name="today">The current date.</param>
    /// <returns><see langword="true"/> if the task is active and its due date is earlier than <paramref name="today"/>.</returns>
    /// <remarks>A task due today is not overdue yet: the user still has the rest of the day.</remarks>
    public static bool CheckOverdue(DateTime? dueDate, TodoTaskStatus status, DateOnly today)
    {
        return status != TodoTaskStatus.Completed
            && dueDate.HasValue
            && DateOnly.FromDateTime(dueDate.Value) < today;
    }
}
