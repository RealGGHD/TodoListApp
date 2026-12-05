namespace TodoListApp.WebApp.Models;

/// <summary>
/// The data for the page that shows the tasks of a to-do list.
/// </summary>
public class TodoListTasksViewModel
{
    /// <summary>
    /// Gets or sets the to-do list.
    /// </summary>
    public TodoListModel TodoList { get; set; } = new TodoListModel();

    /// <summary>
    /// Gets or sets the tasks of the to-do list.
    /// </summary>
    public IReadOnlyList<TodoTaskModel> Tasks { get; set; } = Array.Empty<TodoTaskModel>();

    /// <summary>
    /// Gets or sets a value indicating whether the current user can add, edit and delete tasks.
    /// </summary>
    public bool CanEditTasks { get; set; }
}
