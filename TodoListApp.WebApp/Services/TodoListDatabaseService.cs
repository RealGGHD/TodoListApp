using TodoListApp.WebApp.Data.Entities;
using TodoListApp.WebApp.Data.Repositories;
using TodoListApp.WebApp.Services.Exceptions;
using TodoListApp.WebApp.Services.Models;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Manages the to-do lists of the current user using the application database.
/// </summary>
public class TodoListDatabaseService : ITodoListDatabaseService
{
    private readonly ITodoListRepository repository;
    private readonly ICurrentUserService currentUser;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListDatabaseService"/> class.
    /// </summary>
    /// <param name="repository">The to-do list repository.</param>
    /// <param name="currentUser">The service that identifies the current user.</param>
    public TodoListDatabaseService(ITodoListRepository repository, ICurrentUserService currentUser)
    {
        this.repository = repository;
        this.currentUser = currentUser;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TodoList>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var userId = this.currentUser.UserId;
        var entities = await this.repository.GetForUserAsync(userId, cancellationToken);
        return entities.Select(e => ToModel(e, GetAccess(e, userId))).ToList();
    }

    /// <inheritdoc/>
    public async Task<TodoList> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var (entity, access) = await this.LoadAsync(id, TodoListAccess.Viewer, cancellationToken);
        return ToModel(entity, access);
    }

    /// <inheritdoc/>
    public async Task<TodoList> CreateAsync(TodoList todoList, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        var entity = new TodoListEntity
        {
            Title = todoList.Title.Trim(),
            Description = NormalizeDescription(todoList.Description),
            OwnerId = this.currentUser.UserId,
        };

        entity = await this.repository.AddAsync(entity, cancellationToken);
        return ToModel(entity, TodoListAccess.Owner);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(TodoList todoList, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        var (entity, _) = await this.LoadAsync(todoList.Id, TodoList.ManageAccess, cancellationToken);
        entity.Title = todoList.Title.Trim();
        entity.Description = NormalizeDescription(todoList.Description);
        await this.repository.UpdateAsync(entity, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var (entity, _) = await this.LoadAsync(id, TodoList.ManageAccess, cancellationToken);
        await this.repository.DeleteAsync(entity, cancellationToken);
    }

    /// <summary>
    /// Determines the access a user has to a to-do list.
    /// </summary>
    /// <param name="entity">The to-do list with its shares loaded.</param>
    /// <param name="userId">The user identifier.</param>
    /// <returns>The access the user has to the to-do list.</returns>
    private static TodoListAccess GetAccess(TodoListEntity entity, string userId)
    {
        // The owner check goes first: an owner keeps full rights even if a share row names them too.
        if (string.Equals(entity.OwnerId, userId, StringComparison.Ordinal))
        {
            return TodoListAccess.Owner;
        }

        var share = entity.Shares.FirstOrDefault(s => string.Equals(s.UserId, userId, StringComparison.Ordinal));
        if (share is null)
        {
            return TodoListAccess.None;
        }

        return share.Role switch
        {
            TodoListRole.Editor => TodoListAccess.Editor,
            TodoListRole.Viewer => TodoListAccess.Viewer,
            _ => TodoListAccess.None,
        };
    }

    private static TodoList ToModel(TodoListEntity entity, TodoListAccess access)
    {
        return new TodoList
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            OwnerId = entity.OwnerId,
            Access = access,
        };
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    private async Task<(TodoListEntity Entity, TodoListAccess Access)> LoadAsync(int id, TodoListAccess requiredAccess, CancellationToken cancellationToken)
    {
        var entity = await this.repository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException($"The to-do list with ID {id} does not exist.");

        var access = GetAccess(entity, this.currentUser.UserId);
        if (access < requiredAccess)
        {
            throw new AccessDeniedException($"The current user is not allowed to perform this operation on the to-do list with ID {id}.");
        }

        return (entity, access);
    }
}
