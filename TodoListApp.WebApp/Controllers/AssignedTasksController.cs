using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Data.Entities;
using TodoListApp.WebApp.Data.Repositories;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;
using TodoListApp.WebApp.Services.Exceptions;
using TodoListApp.WebApp.Services.Models;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Shows the tasks assigned to the current user and lets the user change their status.
/// </summary>
public partial class AssignedTasksController : Controller
{
    private readonly ITodoTaskDatabaseService taskService;
    private readonly ILogger<AssignedTasksController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AssignedTasksController"/> class.
    /// </summary>
    /// <param name="taskService">The task service.</param>
    /// <param name="logger">The logger.</param>
    public AssignedTasksController(ITodoTaskDatabaseService taskService, ILogger<AssignedTasksController> logger)
    {
        this.taskService = taskService;
        this.logger = logger;
    }

    /// <summary>
    /// Shows the tasks assigned to the current user (US11), filtered by status (US12) and sorted (US13).
    /// </summary>
    /// <param name="status">Which tasks to show by their status; active tasks by default.</param>
    /// <param name="sortBy">The task property to sort by; the due date by default.</param>
    /// <param name="descending"><see langword="true"/> to sort in descending order.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>The page with the assigned tasks, or a "Bad Request" status code for unknown filter values.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(
        TaskStatusFilter status = TaskStatusFilter.Active,
        TaskSortField sortBy = TaskSortField.DueDate,
        bool descending = false,
        CancellationToken cancellationToken = default)
    {
        if (!this.ModelState.IsValid || !Enum.IsDefined(status) || !Enum.IsDefined(sortBy))
        {
            return this.BadRequest();
        }

        var tasks = await this.taskService.GetAssignedAsync(status, sortBy, descending, cancellationToken);
        return this.View(new AssignedTasksViewModel
        {
            Status = status,
            SortBy = sortBy,
            Descending = descending,
            Tasks = tasks.Select(TodoTaskModel.FromTodoTask).ToList(),
        });
    }

    /// <summary>
    /// Changes the status of a task from the list of assigned tasks (US14).
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="newStatus">The new task status.</param>
    /// <param name="status">The status filter of the list to return to.</param>
    /// <param name="sortBy">The sort field of the list to return to.</param>
    /// <param name="descending">The sort direction of the list to return to.</param>
    /// <param name="cancellationToken">A token that is canceled when the request is aborted.</param>
    /// <returns>A redirect to the list of assigned tasks, or an error status code.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(
        int id,
        TodoTaskStatus newStatus,
        TaskStatusFilter status = TaskStatusFilter.Active,
        TaskSortField sortBy = TaskSortField.DueDate,
        bool descending = false,
        CancellationToken cancellationToken = default)
    {
        if (!this.ModelState.IsValid || !Enum.IsDefined(newStatus) || !Enum.IsDefined(status) || !Enum.IsDefined(sortBy))
        {
            return this.BadRequest();
        }

        try
        {
            await this.taskService.ChangeStatusAsync(id, newStatus, cancellationToken);
            LogStatusChanged(this.logger, id, newStatus);
            this.TempData["StatusMessage"] = $"The task status was changed to \"{TaskStatusDisplay.GetName(newStatus)}\".";
            return this.RedirectToAction(nameof(this.Index), new { status, sortBy, descending });
        }
        catch (EntityNotFoundException ex)
        {
            LogTaskNotFound(this.logger, id, ex);
            return this.NotFound();
        }
        catch (AccessDeniedException ex)
        {
            LogAccessDenied(this.logger, id, ex);
            return this.StatusCode(StatusCodes.Status403Forbidden);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "The status of task {TaskId} was changed to {Status}.")]
    private static partial void LogStatusChanged(ILogger logger, int taskId, TodoTaskStatus status);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Task {TaskId} was not found.")]
    private static partial void LogTaskNotFound(ILogger logger, int taskId, Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Changing the status of task {TaskId} was denied.")]
    private static partial void LogAccessDenied(ILogger logger, int taskId, Exception exception);
}
