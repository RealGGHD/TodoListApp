namespace TodoListApp.WebApp.Services.Models;

/// <summary>
/// Represents a to-do list as the application services see it.
/// </summary>
public class TodoList
{
    /// <summary>
    /// The lowest access a user needs to change or delete a to-do list.
    /// </summary>
    public const TodoListAccess ManageAccess = TodoListAccess.Owner;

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
    /// Gets or sets the access the current user has to the to-do list.
    /// </summary>
    public TodoListAccess Access { get; set; }

    /// <summary>
    /// Gets a value indicating whether the current user can change or delete the to-do list.
    /// </summary>
    public bool CanManage => this.Access >= ManageAccess;
}
