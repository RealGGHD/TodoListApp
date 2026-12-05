using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Data.Entities;

namespace TodoListApp.WebApp.Data.Repositories;

/// <summary>
/// Provides CRUD operations for the to-do lists using Entity Framework Core.
/// </summary>
public class TodoListRepository : ITodoListRepository
{
    private readonly TodoListDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public TodoListRepository(TodoListDbContext context)
    {
        this.context = context;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TodoListEntity>> GetForUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await this.context.TodoLists
            .AsNoTracking()
            .Include(l => l.Shares)
            .Where(l => l.OwnerId == userId || l.Shares.Any(s => s.UserId == userId))
            .OrderBy(l => l.Title)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TodoListEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return this.context.TodoLists
            .Include(l => l.Shares)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<TodoListEntity> AddAsync(TodoListEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _ = this.context.TodoLists.Add(entity);
        _ = await this.context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(TodoListEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _ = this.context.TodoLists.Update(entity);
        _ = await this.context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(TodoListEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _ = this.context.TodoLists.Remove(entity);
        _ = await this.context.SaveChangesAsync(cancellationToken);
    }
}
