using TodoListApp.WebApp.Data.Entities;
using TodoListApp.WebApp.Data.Repositories;
using TodoListApp.WebApp.Services.Models;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Manages the tasks in the to-do lists of the current user.
/// </summary>
public interface ITodoTaskDatabaseService
{
    /// <summary>
    /// Gets the tasks of a to-do list the current user can see.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The tasks, active ones first, then by due date and title.</returns>
    /// <exception cref="Exceptions.EntityNotFoundException">The to-do list does not exist.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">The current user cannot see the to-do list.</exception>
    Task<IReadOnlyList<TodoTask>> GetByTodoListAsync(int todoListId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a task the current user can see: a task of a visible to-do list, or a task assigned to the user.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The task.</returns>
    /// <exception cref="Exceptions.EntityNotFoundException">The task does not exist.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">The current user cannot see the task.</exception>
    Task<TodoTask> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the users a task of a to-do list can be assigned to: the list owner and the users the list is shared with.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The users, the list owner first.</returns>
    /// <exception cref="Exceptions.EntityNotFoundException">The to-do list does not exist.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">The current user cannot see the to-do list.</exception>
    Task<IReadOnlyList<UserInfo>> GetAssignableUsersAsync(int todoListId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new task to a to-do list and assigns it to the current user.
    /// </summary>
    /// <param name="task">The to-do list identifier, title, description and due date of the new task.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The created task.</returns>
    /// <exception cref="Exceptions.EntityNotFoundException">The to-do list does not exist.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">The current user is not allowed to add tasks to the to-do list.</exception>
    Task<TodoTask> CreateAsync(TodoTask task, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the title, description, due date, status and assignee of a task.
    /// </summary>
    /// <param name="task">The task identifier and its new properties.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the operation.</returns>
    /// <exception cref="Exceptions.EntityNotFoundException">The task does not exist.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">The current user is not allowed to edit the task.</exception>
    /// <exception cref="Exceptions.InvalidAssigneeException">The new assignee cannot see the to-do list.</exception>
    Task UpdateAsync(TodoTask task, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the tasks assigned to the current user.
    /// </summary>
    /// <param name="statusFilter">Which tasks to get by their status.</param>
    /// <param name="sortBy">The task property to sort by.</param>
    /// <param name="descending"><see langword="true"/> to sort in descending order; otherwise, <see langword="false"/>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The tasks assigned to the current user.</returns>
    Task<IReadOnlyList<TodoTask>> GetAssignedAsync(
        TaskStatusFilter statusFilter,
        TaskSortField sortBy,
        bool descending,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the status of a task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="status">The new task status.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the operation.</returns>
    /// <exception cref="Exceptions.EntityNotFoundException">The task does not exist.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">The task is not assigned to the current user, and the user cannot edit the tasks of its to-do list.</exception>
    Task ChangeStatusAsync(int id, TodoTaskStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the operation.</returns>
    /// <exception cref="Exceptions.EntityNotFoundException">The task does not exist.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">The current user is not allowed to delete the task.</exception>
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
