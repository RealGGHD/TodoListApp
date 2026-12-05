using TodoListApp.WebApp.Services.Models;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Manages the to-do lists of the current user.
/// </summary>
public interface ITodoListDatabaseService
{
    /// <summary>
    /// Gets the to-do lists the current user owns or that are shared with the user.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The to-do lists, ordered by title.</returns>
    Task<IReadOnlyList<TodoList>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a to-do list the current user can see.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The to-do list.</returns>
    /// <exception cref="Exceptions.EntityNotFoundException">The to-do list does not exist.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">The current user cannot see the to-do list.</exception>
    Task<TodoList> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new to-do list owned by the current user.
    /// </summary>
    /// <param name="todoList">The title and description of the new to-do list.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The created to-do list.</returns>
    Task<TodoList> CreateAsync(TodoList todoList, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the title and description of a to-do list.
    /// </summary>
    /// <param name="todoList">The to-do list identifier and its new title and description.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the operation.</returns>
    /// <exception cref="Exceptions.EntityNotFoundException">The to-do list does not exist.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">The current user is not allowed to change the to-do list.</exception>
    Task UpdateAsync(TodoList todoList, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a to-do list together with its tasks.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the operation.</returns>
    /// <exception cref="Exceptions.EntityNotFoundException">The to-do list does not exist.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">The current user is not allowed to delete the to-do list.</exception>
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
