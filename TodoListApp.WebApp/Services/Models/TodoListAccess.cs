namespace TodoListApp.WebApp.Services.Models;

/// <summary>
/// Describes the access the current user has to a to-do list.
/// </summary>
public enum TodoListAccess
{
    /// <summary>
    /// The user cannot see the to-do list.
    /// </summary>
    None = 0,

    /// <summary>
    /// The to-do list is shared with the user with read-only access.
    /// </summary>
    Viewer = 1,

    /// <summary>
    /// The to-do list is shared with the user with full access to its tasks.
    /// </summary>
    Editor = 2,

    /// <summary>
    /// The user created the to-do list.
    /// </summary>
    Owner = 3,
}
