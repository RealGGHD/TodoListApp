namespace TodoListApp.WebApp.Data.Entities;

/// <summary>
/// Describes the access a user is granted to a shared to-do list.
/// </summary>
public enum TodoListRole
{
    /// <summary>
    /// The user has read-only access to the to-do list and its tasks.
    /// </summary>
    Viewer = 0,

    /// <summary>
    /// The user has full access to the to-do list and its tasks.
    /// </summary>
    Editor = 1,
}
