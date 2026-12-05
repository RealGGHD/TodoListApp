using TodoListApp.WebApp.Data.Entities;

namespace TodoListApp.WebApp.Data.Repositories;

/// <summary>
/// Provides CRUD operations for the to-do lists stored in the database.
/// </summary>
public interface ITodoListRepository
{
    /// <summary>
    /// Gets the to-do lists the user owns or that are shared with the user.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The to-do lists with their shares, ordered by title.</returns>
    Task<IReadOnlyList<TodoListEntity>> GetForUserAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The to-do list with its shares, or <see langword="null"/> if it does not exist.</returns>
    Task<TodoListEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new to-do list.
    /// </summary>
    /// <param name="entity">The to-do list to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The added to-do list with its generated identifier.</returns>
    Task<TodoListEntity> AddAsync(TodoListEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the changes made to a to-do list that was loaded by this repository.
    /// </summary>
    /// <param name="entity">The changed to-do list.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the operation.</returns>
    Task UpdateAsync(TodoListEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a to-do list together with its tasks and shares.
    /// </summary>
    /// <param name="entity">The to-do list to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the operation.</returns>
    Task DeleteAsync(TodoListEntity entity, CancellationToken cancellationToken = default);
}
