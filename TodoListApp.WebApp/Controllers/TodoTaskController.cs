using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;
using TodoListApp.WebApp.Services.Exceptions;
using TodoListApp.WebApp.Services.Models;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Shows the tasks of a to-do list and lets the user view, add, edit and delete them.
/// </summary>
public partial class TodoTaskController : Controller
{
    private readonly ITodoTaskDatabaseService taskService;
    private readonly ITodoListDatabaseService listService;
    private readonly ILogger<TodoTaskController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskController"/> class.
    /// </summary>
    /// <param name="taskService">The task service.</param>
    /// <param name="listService">The to-do list service.</param>
    /// <param name="logger">The logger.</param>
    public TodoTaskController(ITodoTaskDatabaseService taskService, ITodoListDatabaseService listService, ILogger<TodoTaskController> logger)
    {
        this.taskService = taskService;
        this.listService = listService;
        this.logger = logger;
    }

    /// <summary>
    /// Shows the tasks of a to-do list (US05) and highlights the overdue ones (US10).
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>The page with the tasks, or an error status code.</returns>
    [HttpGet("TodoList/{todoListId:int}/Tasks")]
    public Task<IActionResult> Index(int todoListId, CancellationToken cancellationToken)
    {
        return this.HandleErrorsAsync(todoListId, async () =>
        {
            var todoList = await this.listService.GetByIdAsync(todoListId, cancellationToken);
            var tasks = await this.taskService.GetByTodoListAsync(todoListId, cancellationToken);
            return this.View(new TodoListTasksViewModel
            {
                TodoList = TodoListModel.FromTodoList(todoList),
                Tasks = tasks.Select(TodoTaskModel.FromTodoTask).ToList(),
                CanEditTasks = todoList.Access >= TodoTaskDatabaseService.EditTasksAccess,
            });
        });
    }

    /// <summary>
    /// Shows the details of a task (US06).
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>The task details page, or an error status code.</returns>
    [HttpGet("Tasks/{id:int}")]
    public Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        return this.HandleErrorsAsync(id, async () =>
        {
            var task = await this.taskService.GetByIdAsync(id, cancellationToken);
            return this.View(TodoTaskModel.FromTodoTask(task));
        });
    }

    /// <summary>
    /// Shows the form for adding a new task to a to-do list (US07).
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>The page with an empty task form, or an error status code.</returns>
    [HttpGet("TodoList/{todoListId:int}/Tasks/Create")]
    public Task<IActionResult> Create(int todoListId, CancellationToken cancellationToken)
    {
        return this.HandleErrorsAsync(todoListId, async () =>
        {
            var todoList = await this.LoadListForNewTaskAsync(todoListId, cancellationToken);
            return this.View(new TodoTaskModel { TodoListId = todoListId, TodoListTitle = todoList.Title });
        });
    }

    /// <summary>
    /// Adds a new task to a to-do list and assigns it to the current user (US07).
    /// </summary>
    /// <param name="todoListId">The to-do list identifier from the route.</param>
    /// <param name="model">The task properties entered by the user.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>A redirect to the tasks of the to-do list, the form with validation errors, or an error status code.</returns>
    [HttpPost("TodoList/{todoListId:int}/Tasks/Create")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(int todoListId, TodoTaskModel model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        return this.HandleErrorsAsync(todoListId, async () =>
        {
            model.TodoListId = todoListId;
            if (!this.ModelState.IsValid)
            {
                var todoList = await this.LoadListForNewTaskAsync(todoListId, cancellationToken);
                model.TodoListTitle = todoList.Title;
                return this.View(model);
            }

            var created = await this.taskService.CreateAsync(model.ToTodoTask(), cancellationToken);
            LogTaskCreated(this.logger, created.Id, todoListId);
            return this.RedirectToAction(nameof(this.Index), new { todoListId });
        });
    }

    /// <summary>
    /// Shows the form for editing a task (US09).
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>The page with the task form, or an error status code.</returns>
    [HttpGet("Tasks/{id:int}/Edit")]
    public Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        return this.HandleErrorsAsync(id, async () =>
        {
            var model = await this.LoadEditableAsync(id, cancellationToken);
            model.AssigneeOptions = await this.GetAssigneeOptionsAsync(model.TodoListId, cancellationToken);
            return this.View(model);
        });
    }

    /// <summary>
    /// Saves the changes made to a task (US09).
    /// </summary>
    /// <param name="id">The task identifier from the route.</param>
    /// <param name="model">The task properties entered by the user.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>A redirect to the task details, the form with validation errors, or an error status code.</returns>
    [HttpPost("Tasks/{id:int}/Edit")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(int id, TodoTaskModel model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (id != model.Id)
        {
            return Task.FromResult<IActionResult>(this.BadRequest());
        }

        return this.HandleErrorsAsync(id, async () =>
        {
            var current = await this.LoadEditableAsync(id, cancellationToken);
            model.TodoListId = current.TodoListId;
            model.AssigneeOptions = await this.GetAssigneeOptionsAsync(current.TodoListId, cancellationToken);
            if (!model.AssigneeOptions.Any(o => o.Value == model.AssigneeId))
            {
                this.ModelState.AddModelError(nameof(model.AssigneeId), "Choose a user who can see this to-do list.");
            }

            if (!this.ModelState.IsValid)
            {
                model.TodoListTitle = current.TodoListTitle;
                model.CreatedDate = current.CreatedDate;
                return this.View(model);
            }

            await this.taskService.UpdateAsync(model.ToTodoTask(), cancellationToken);
            LogTaskUpdated(this.logger, id);
            return this.RedirectToAction(nameof(this.Details), new { id });
        });
    }

    /// <summary>
    /// Asks the user to confirm deleting a task (US08).
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>The confirmation page, or an error status code.</returns>
    [HttpGet("Tasks/{id:int}/Delete")]
    public Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return this.HandleErrorsAsync(id, async () => this.View(await this.LoadEditableAsync(id, cancellationToken)));
    }

    /// <summary>
    /// Deletes a task after the user confirmed it (US08).
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>A redirect to the tasks of the to-do list, or an error status code.</returns>
    [HttpPost("Tasks/{id:int}/Delete")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        return this.HandleErrorsAsync(id, async () =>
        {
            var task = await this.taskService.GetByIdAsync(id, cancellationToken);
            await this.taskService.DeleteAsync(id, cancellationToken);
            LogTaskDeleted(this.logger, id);
            return this.RedirectToAction(nameof(this.Index), new { todoListId = task.TodoListId });
        });
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Task {TaskId} was created in to-do list {TodoListId}.")]
    private static partial void LogTaskCreated(ILogger logger, int taskId, int todoListId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Task {TaskId} was updated.")]
    private static partial void LogTaskUpdated(ILogger logger, int taskId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Task {TaskId} was deleted.")]
    private static partial void LogTaskDeleted(ILogger logger, int taskId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Item {ItemId} requested by a task page was not found.")]
    private static partial void LogNotFound(ILogger logger, int itemId, Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Access to item {ItemId} requested by a task page was denied.")]
    private static partial void LogAccessDenied(ILogger logger, int itemId, Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Task {TaskId} was not saved: {Reason}")]
    private static partial void LogTaskRejected(ILogger logger, int taskId, string reason);

    private async Task<TodoList> LoadListForNewTaskAsync(int todoListId, CancellationToken cancellationToken)
    {
        var todoList = await this.listService.GetByIdAsync(todoListId, cancellationToken);
        if (todoList.Access < TodoTaskDatabaseService.EditTasksAccess)
        {
            throw new AccessDeniedException($"The current user cannot add tasks to the to-do list with ID {todoListId}.");
        }

        return todoList;
    }

    private async Task<TodoTaskModel> LoadEditableAsync(int id, CancellationToken cancellationToken)
    {
        var task = await this.taskService.GetByIdAsync(id, cancellationToken);
        if (!task.CanEdit)
        {
            throw new AccessDeniedException($"The current user cannot edit the task with ID {id}.");
        }

        return TodoTaskModel.FromTodoTask(task);
    }

    private async Task<IReadOnlyList<SelectListItem>> GetAssigneeOptionsAsync(int todoListId, CancellationToken cancellationToken)
    {
        var users = await this.taskService.GetAssignableUsersAsync(todoListId, cancellationToken);
        return users.Select(u => new SelectListItem(u.Name, u.Id)).ToList();
    }

    private async Task<IActionResult> HandleErrorsAsync(int id, Func<Task<IActionResult>> action)
    {
        try
        {
            return await action();
        }
        catch (EntityNotFoundException ex)
        {
            LogNotFound(this.logger, id, ex);
            return this.NotFound();
        }
        catch (AccessDeniedException ex)
        {
            LogAccessDenied(this.logger, id, ex);
            return this.StatusCode(StatusCodes.Status403Forbidden);
        }
        catch (InvalidAssigneeException ex)
        {
            LogTaskRejected(this.logger, id, ex.Message);
            return this.BadRequest();
        }
    }
}
