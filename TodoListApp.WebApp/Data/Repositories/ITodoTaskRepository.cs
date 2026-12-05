using TodoListApp.WebApp.Data.Entities;

namespace TodoListApp.WebApp.Data.Repositories;

/// <summary>
/// Provides CRUD operations for the to-do tasks stored in the database.
/// </summary>
public interface ITodoTaskRepository
{
    /// <summary>
    /// Gets the tasks of a to-do list.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The tasks, active ones first, then by due date and title.</returns>
    Task<IReadOnlyList<TodoTaskEntity>> GetByTodoListAsync(int todoListId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the tasks assigned to a user that have one of the given statuses.
    /// </summary>
    /// <param name="assigneeId">The identifier of the user the tasks are assigned to.</param>
    /// <param name="statuses">The statuses of the tasks to get.</param>
    /// <param name="sortBy">The task property to sort by.</param>
    /// <param name="descending"><see langword="true"/> to sort in descending order; otherwise, <see langword="false"/>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The tasks with their to-do lists and the list shares.</returns>
    Task<IReadOnlyList<TodoTaskEntity>> GetAssignedAsync(
        string assigneeId,
        IReadOnlyCollection<TodoTaskStatus> statuses,
        TaskSortField sortBy,
        bool descending,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a task by its identifier.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The task with its to-do list and the list shares, or <see langword="null"/> if it does not exist.</returns>
    Task<TodoTaskEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new task.
    /// </summary>
    /// <param name="entity">The task to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The added task with its generated identifier.</returns>
    Task<TodoTaskEntity> AddAsync(TodoTaskEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the changes made to a task that was loaded by this repository.
    /// </summary>
    /// <param name="entity">The changed task.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the operation.</returns>
    Task UpdateAsync(TodoTaskEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a task together with its tags and comments.
    /// </summary>
    /// <param name="entity">The task to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the operation.</returns>
    Task DeleteAsync(TodoTaskEntity entity, CancellationToken cancellationToken = default);
}
