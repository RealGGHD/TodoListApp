using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;
using TodoListApp.WebApp.Services.Exceptions;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Shows the to-do lists of the current user and lets the user add, edit and delete them.
/// </summary>
public partial class TodoListController : Controller
{
    private readonly ITodoListDatabaseService todoListService;
    private readonly ILogger<TodoListController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="todoListService">The to-do list service.</param>
    /// <param name="logger">The logger.</param>
    public TodoListController(ITodoListDatabaseService todoListService, ILogger<TodoListController> logger)
    {
        this.todoListService = todoListService;
        this.logger = logger;
    }

    /// <summary>
    /// Shows the to-do lists of the current user (US01).
    /// </summary>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>The page with the to-do lists.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var todoLists = await this.todoListService.GetAllAsync(cancellationToken);
        return this.View(todoLists.Select(TodoListModel.FromTodoList).ToList());
    }

    /// <summary>
    /// Shows the form for adding a new to-do list (US02).
    /// </summary>
    /// <returns>The page with an empty to-do list form.</returns>
    [HttpGet]
    public IActionResult Create()
    {
        return this.View(new TodoListModel());
    }

    /// <summary>
    /// Adds a new to-do list (US02).
    /// </summary>
    /// <param name="model">The title and description entered by the user.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>A redirect to the to-do lists, or the form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TodoListModel model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (!this.ModelState.IsValid)
        {
            return this.View(model);
        }

        var created = await this.todoListService.CreateAsync(model.ToTodoList(), cancellationToken);
        LogTodoListCreated(this.logger, created.Id);
        return this.RedirectToAction(nameof(this.Index));
    }

    /// <summary>
    /// Shows the form for editing a to-do list (US04).
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>The page with the to-do list form, or an error status code.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        return await this.ShowManagePageAsync(id, null, cancellationToken);
    }

    /// <summary>
    /// Saves the changes made to a to-do list (US04).
    /// </summary>
    /// <param name="id">The to-do list identifier from the route.</param>
    /// <param name="model">The title and description entered by the user.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>A redirect to the to-do lists, the form with validation errors, or an error status code.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TodoListModel model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (id != model.Id)
        {
            return this.BadRequest();
        }

        if (!this.ModelState.IsValid)
        {
            return await this.ShowManagePageAsync(id, model, cancellationToken);
        }

        try
        {
            await this.todoListService.UpdateAsync(model.ToTodoList(), cancellationToken);
            LogTodoListUpdated(this.logger, id);
            return this.RedirectToAction(nameof(this.Index));
        }
        catch (EntityNotFoundException ex)
        {
            return this.HandleNotFound(id, ex);
        }
        catch (AccessDeniedException ex)
        {
            return this.HandleAccessDenied(id, ex);
        }
    }

    /// <summary>
    /// Asks the user to confirm deleting a to-do list (US03).
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>The confirmation page, or an error status code.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return await this.ShowManagePageAsync(id, null, cancellationToken);
    }

    /// <summary>
    /// Deletes a to-do list after the user confirmed it (US03).
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>A redirect to the to-do lists, or an error status code.</returns>
    [HttpPost]
    [ActionName(nameof(Delete))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        try
        {
            await this.todoListService.DeleteAsync(id, cancellationToken);
            LogTodoListDeleted(this.logger, id);
            return this.RedirectToAction(nameof(this.Index));
        }
        catch (EntityNotFoundException ex)
        {
            return this.HandleNotFound(id, ex);
        }
        catch (AccessDeniedException ex)
        {
            return this.HandleAccessDenied(id, ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "To-do list {TodoListId} was created.")]
    private static partial void LogTodoListCreated(ILogger logger, int todoListId);

    [LoggerMessage(Level = LogLevel.Information, Message = "To-do list {TodoListId} was updated.")]
    private static partial void LogTodoListUpdated(ILogger logger, int todoListId);

    [LoggerMessage(Level = LogLevel.Information, Message = "To-do list {TodoListId} was deleted.")]
    private static partial void LogTodoListDeleted(ILogger logger, int todoListId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "To-do list {TodoListId} was not found.")]
    private static partial void LogTodoListNotFound(ILogger logger, int todoListId, Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Access to to-do list {TodoListId} was denied.")]
    private static partial void LogTodoListAccessDenied(ILogger logger, int todoListId, Exception exception);

    private async Task<IActionResult> ShowManagePageAsync(int id, TodoListModel? enteredModel, CancellationToken cancellationToken)
    {
        try
        {
            var todoList = await this.todoListService.GetByIdAsync(id, cancellationToken);
            if (!todoList.CanManage)
            {
                return this.HandleAccessDenied(id, new AccessDeniedException($"The current user cannot manage the to-do list with ID {id}."));
            }

            if (enteredModel is not null)
            {
                // Show the form again with what the user entered and the validation errors.
                enteredModel.Access = todoList.Access;
                enteredModel.CanManage = true;
                return this.View(enteredModel);
            }

            return this.View(TodoListModel.FromTodoList(todoList));
        }
        catch (EntityNotFoundException ex)
        {
            return this.HandleNotFound(id, ex);
        }
        catch (AccessDeniedException ex)
        {
            return this.HandleAccessDenied(id, ex);
        }
    }

    private NotFoundResult HandleNotFound(int id, EntityNotFoundException exception)
    {
        LogTodoListNotFound(this.logger, id, exception);
        return this.NotFound();
    }

    private StatusCodeResult HandleAccessDenied(int id, AccessDeniedException exception)
    {
        LogTodoListAccessDenied(this.logger, id, exception);
        return this.StatusCode(StatusCodes.Status403Forbidden);
    }
}
