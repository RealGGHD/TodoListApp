namespace TodoListApp.WebApp.Data.Entities;

/// <summary>
/// Represents a to-do list stored in the database.
/// </summary>
public class TodoListEntity
{
    /// <summary>
    /// Gets or sets the to-do list identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the short name of the to-do list.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the text that explains what the to-do list is for.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user who created the to-do list.
    /// </summary>
    public string OwnerId { get; set; } = string.Empty;

    /// <summary>
    /// Gets the tasks that belong to the to-do list.
    /// </summary>
    public ICollection<TodoTaskEntity> Tasks { get; } = new List<TodoTaskEntity>();

    /// <summary>
    /// Gets the users the to-do list is shared with.
    /// </summary>
    public ICollection<TodoListShareEntity> Shares { get; } = new List<TodoListShareEntity>();
}
