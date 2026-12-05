using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Data.Entities;

namespace TodoListApp.WebApp.Data.Repositories;

/// <summary>
/// Provides CRUD operations for the to-do tasks using Entity Framework Core.
/// </summary>
public class TodoTaskRepository : ITodoTaskRepository
{
    private readonly TodoListDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public TodoTaskRepository(TodoListDbContext context)
    {
        this.context = context;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TodoTaskEntity>> GetByTodoListAsync(int todoListId, CancellationToken cancellationToken = default)
    {
        return await this.context.Tasks
            .AsNoTracking()
            .Where(t => t.TodoListId == todoListId)
            .OrderBy(t => t.Status == TodoTaskStatus.Completed)
            .ThenBy(t => t.DueDate == null)
            .ThenBy(t => t.DueDate)
            .ThenBy(t => t.Title)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TodoTaskEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return this.context.Tasks
            .Include(t => t.TodoList)
            .ThenInclude(l => l!.Shares)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<TodoTaskEntity> AddAsync(TodoTaskEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _ = this.context.Tasks.Add(entity);
        _ = await this.context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(TodoTaskEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _ = this.context.Tasks.Update(entity);
        _ = await this.context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(TodoTaskEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _ = this.context.Tasks.Remove(entity);
        _ = await this.context.SaveChangesAsync(cancellationToken);
    }
}
