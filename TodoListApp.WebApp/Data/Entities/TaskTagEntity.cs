namespace TodoListApp.WebApp.Data.Entities;

/// <summary>
/// Represents the link between a task and a tag (many-to-many relationship).
/// </summary>
public class TaskTagEntity
{
    /// <summary>
    /// Gets or sets the task identifier.
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Gets or sets the task.
    /// </summary>
    public TodoTaskEntity? Task { get; set; }

    /// <summary>
    /// Gets or sets the tag identifier.
    /// </summary>
    public int TagId { get; set; }

    /// <summary>
    /// Gets or sets the tag.
    /// </summary>
    public TagEntity? Tag { get; set; }
}
