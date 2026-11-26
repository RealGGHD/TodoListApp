namespace TodoListApp.WebApp.Data.Entities;

/// <summary>
/// Represents a to-do list item (task) stored in the database.
/// </summary>
public class TodoTaskEntity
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
    /// Gets or sets the date when the task was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets the task due date.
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
    /// Gets or sets the identifier of the to-do list the task belongs to.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the to-do list the task belongs to.
    /// </summary>
    public TodoListEntity? TodoList { get; set; }

    /// <summary>
    /// Gets the links between the task and its tags.
    /// </summary>
    public ICollection<TaskTagEntity> TaskTags { get; } = new List<TaskTagEntity>();

    /// <summary>
    /// Gets the comments added to the task.
    /// </summary>
    public ICollection<CommentEntity> Comments { get; } = new List<CommentEntity>();
}
