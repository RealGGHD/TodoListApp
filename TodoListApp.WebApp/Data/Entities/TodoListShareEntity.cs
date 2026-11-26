namespace TodoListApp.WebApp.Data.Entities;

/// <summary>
/// Represents a to-do list shared with another user.
/// </summary>
public class TodoListShareEntity
{
    /// <summary>
    /// Gets or sets the identifier of the shared to-do list.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the shared to-do list.
    /// </summary>
    public TodoListEntity? TodoList { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user the to-do list is shared with.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the access the user is granted.
    /// </summary>
    public TodoListRole Role { get; set; }
}
