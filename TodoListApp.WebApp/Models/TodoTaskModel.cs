using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using TodoListApp.WebApp.Data.Entities;
using TodoListApp.WebApp.Services.Models;

namespace TodoListApp.WebApp.Models;

/// <summary>
/// Carries task data between the controller and the views, and validates the form input.
/// </summary>
public class TodoTaskModel
{
    /// <summary>
    /// The maximum length of a task title.
    /// </summary>
    public const int TitleMaxLength = 200;

    /// <summary>
    /// The maximum length of a task description.
    /// </summary>
    public const int DescriptionMaxLength = 1000;

    /// <summary>
    /// Gets or sets the task identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the to-do list the task belongs to.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the task title.
    /// </summary>
    [Required(ErrorMessage = "Enter a title.")]
    [StringLength(TitleMaxLength, ErrorMessage = "The title must be at most {1} characters long.")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the task description.
    /// </summary>
    [StringLength(DescriptionMaxLength, ErrorMessage = "The description must be at most {1} characters long.")]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the date the task is due.
    /// </summary>
    [DataType(DataType.Date)]
    [Display(Name = "Due date")]
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the task status.
    /// </summary>
    [EnumDataType(typeof(TodoTaskStatus), ErrorMessage = "Choose a valid status.")]
    public TodoTaskStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user the task is assigned to.
    /// </summary>
    [Display(Name = "Assignee")]
    public string AssigneeId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display name of the user the task is assigned to.
    /// </summary>
    [BindNever]
    public string AssigneeName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the title of the to-do list the task belongs to.
    /// </summary>
    [BindNever]
    public string TodoListTitle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date and time (UTC) when the task was created.
    /// </summary>
    [BindNever]
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the due date has passed and the task is not completed.
    /// </summary>
    [BindNever]
    public bool IsOverdue { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the current user can edit or delete the task.
    /// </summary>
    [BindNever]
    public bool CanEdit { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the current user can change the task status.
    /// </summary>
    [BindNever]
    public bool CanChangeStatus { get; set; }

    /// <summary>
    /// Gets or sets the users the task can be assigned to, for the assignee drop-down list.
    /// </summary>
    [BindNever]
    public IReadOnlyList<SelectListItem> AssigneeOptions { get; set; } = Array.Empty<SelectListItem>();

    /// <summary>
    /// Creates a model from a task returned by the services.
    /// </summary>
    /// <param name="task">The task.</param>
    /// <returns>The model.</returns>
    public static TodoTaskModel FromTodoTask(TodoTask task)
    {
        ArgumentNullException.ThrowIfNull(task);

        return new TodoTaskModel
        {
            Id = task.Id,
            TodoListId = task.TodoListId,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Status = task.Status,
            AssigneeId = task.AssigneeId,
            AssigneeName = task.AssigneeName,
            TodoListTitle = task.TodoListTitle,
            CreatedDate = task.CreatedDate,
            IsOverdue = task.IsOverdue,
            CanEdit = task.CanEdit,
            CanChangeStatus = task.CanChangeStatus,
        };
    }

    /// <summary>
    /// Creates a task to pass to the services from the form input.
    /// </summary>
    /// <returns>The task.</returns>
    public TodoTask ToTodoTask()
    {
        return new TodoTask
        {
            Id = this.Id,
            TodoListId = this.TodoListId,
            Title = this.Title,
            Description = this.Description,
            DueDate = this.DueDate,
            Status = this.Status,
            AssigneeId = this.AssigneeId,
        };
    }
}
