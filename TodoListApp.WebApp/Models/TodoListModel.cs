using System.ComponentModel.DataAnnotations;
using TodoListApp.WebApp.Services.Models;

namespace TodoListApp.WebApp.Models;

/// <summary>
/// Carries to-do list data between the controller and the views, and validates the form input.
/// </summary>
public class TodoListModel
{
    /// <summary>
    /// The maximum length of a to-do list title.
    /// </summary>
    public const int TitleMaxLength = 100;

    /// <summary>
    /// The maximum length of a to-do list description.
    /// </summary>
    public const int DescriptionMaxLength = 500;

    /// <summary>
    /// Gets or sets the to-do list identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the short name of the to-do list.
    /// </summary>
    [Required(ErrorMessage = "Enter a title.")]
    [StringLength(TitleMaxLength, ErrorMessage = "The title must be at most {1} characters long.")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the text that explains what the to-do list is for.
    /// </summary>
    [StringLength(DescriptionMaxLength, ErrorMessage = "The description must be at most {1} characters long.")]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the access the current user has to the to-do list.
    /// </summary>
    public TodoListAccess Access { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the current user can change or delete the to-do list.
    /// </summary>
    public bool CanManage { get; set; }

    /// <summary>
    /// Creates a model from a to-do list returned by the services.
    /// </summary>
    /// <param name="todoList">The to-do list.</param>
    /// <returns>The model.</returns>
    public static TodoListModel FromTodoList(TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        return new TodoListModel
        {
            Id = todoList.Id,
            Title = todoList.Title,
            Description = todoList.Description,
            Access = todoList.Access,
            CanManage = todoList.CanManage,
        };
    }

    /// <summary>
    /// Creates a to-do list to pass to the services from the form input.
    /// </summary>
    /// <returns>The to-do list.</returns>
    public TodoList ToTodoList()
    {
        return new TodoList
        {
            Id = this.Id,
            Title = this.Title,
            Description = this.Description,
        };
    }
}
