using TodoListApp.WebApp.Data.Entities;
using TodoListApp.WebApp.Data.Repositories;
using TodoListApp.WebApp.Services.Exceptions;
using TodoListApp.WebApp.Services.Models;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Manages the tasks in the to-do lists of the current user using the application database.
/// </summary>
public class TodoTaskDatabaseService : ITodoTaskDatabaseService
{
    /// <summary>
    /// The lowest access a user needs to add, edit or delete the tasks of a to-do list.
    /// </summary>
    public const TodoListAccess EditTasksAccess = TodoListAccess.Editor;

    private readonly ITodoTaskRepository taskRepository;
    private readonly ITodoListRepository listRepository;
    private readonly ICurrentUserService currentUser;
    private readonly IUserDirectory users;
    private readonly TimeProvider timeProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskDatabaseService"/> class.
    /// </summary>
    /// <param name="taskRepository">The task repository.</param>
    /// <param name="listRepository">The to-do list repository.</param>
    /// <param name="currentUser">The service that identifies the current user.</param>
    /// <param name="users">The directory of application users.</param>
    /// <param name="timeProvider">The provider of the current time.</param>
    public TodoTaskDatabaseService(
        ITodoTaskRepository taskRepository,
        ITodoListRepository listRepository,
        ICurrentUserService currentUser,
        IUserDirectory users,
        TimeProvider timeProvider)
    {
        this.taskRepository = taskRepository;
        this.listRepository = listRepository;
        this.currentUser = currentUser;
        this.users = users;
        this.timeProvider = timeProvider;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TodoTask>> GetByTodoListAsync(int todoListId, CancellationToken cancellationToken = default)
    {
        var (list, access) = await this.LoadListAsync(todoListId, TodoListAccess.Viewer, cancellationToken);
        var entities = await this.taskRepository.GetByTodoListAsync(todoListId, cancellationToken);
        return entities.Select(e => this.ToModel(e, list, access)).ToList();
    }

    /// <inheritdoc/>
    public async Task<TodoTask> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await this.LoadTaskAsync(id, cancellationToken);
        var access = TodoListAccessRules.GetAccess(entity.TodoList!, this.currentUser.UserId);
        if (access == TodoListAccess.None && !this.IsAssignedToCurrentUser(entity))
        {
            throw new AccessDeniedException($"The current user cannot see the task with ID {id}.");
        }

        return this.ToModel(entity, entity.TodoList!, access);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<UserInfo>> GetAssignableUsersAsync(int todoListId, CancellationToken cancellationToken = default)
    {
        var (list, _) = await this.LoadListAsync(todoListId, TodoListAccess.Viewer, cancellationToken);
        return this.users.GetUsers(TodoListAccessRules.GetMemberIds(list));
    }

    /// <inheritdoc/>
    public async Task<TodoTask> CreateAsync(TodoTask task, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);

        var (list, access) = await this.LoadListAsync(task.TodoListId, EditTasksAccess, cancellationToken);
        var entity = new TodoTaskEntity
        {
            Title = task.Title.Trim(),
            Description = InputText.NormalizeOptional(task.Description),
            CreatedDate = this.timeProvider.GetUtcNow().UtcDateTime,
            DueDate = task.DueDate?.Date,
            Status = TodoTaskStatus.NotStarted,
            AssigneeId = this.currentUser.UserId,
            TodoListId = list.Id,
        };

        entity = await this.taskRepository.AddAsync(entity, cancellationToken);
        return this.ToModel(entity, list, access);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(TodoTask task, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);

        var entity = await this.LoadEditableTaskAsync(task.Id, cancellationToken);
        if (!TodoListAccessRules.GetMemberIds(entity.TodoList!).Contains(task.AssigneeId, StringComparer.Ordinal))
        {
            throw new ArgumentException("The task can only be assigned to a user who can see the to-do list.", nameof(task));
        }

        entity.Title = task.Title.Trim();
        entity.Description = InputText.NormalizeOptional(task.Description);
        entity.DueDate = task.DueDate?.Date;
        entity.Status = task.Status;
        entity.AssigneeId = task.AssigneeId;
        await this.taskRepository.UpdateAsync(entity, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TodoTask>> GetAssignedAsync(
        TaskStatusFilter statusFilter,
        TaskSortField sortBy,
        bool descending,
        CancellationToken cancellationToken = default)
    {
        var userId = this.currentUser.UserId;
        var entities = await this.taskRepository.GetAssignedAsync(userId, GetStatuses(statusFilter), sortBy, descending, cancellationToken);
        return entities
            .Select(e => this.ToModel(e, e.TodoList!, TodoListAccessRules.GetAccess(e.TodoList!, userId)))
            .ToList();
    }

    /// <inheritdoc/>
    public async Task ChangeStatusAsync(int id, TodoTaskStatus status, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown task status.");
        }

        var entity = await this.LoadTaskAsync(id, cancellationToken);
        var access = TodoListAccessRules.GetAccess(entity.TodoList!, this.currentUser.UserId);
        if (access < EditTasksAccess && !this.IsAssignedToCurrentUser(entity))
        {
            throw new AccessDeniedException($"The current user is not allowed to change the status of the task with ID {id}.");
        }

        entity.Status = status;
        await this.taskRepository.UpdateAsync(entity, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await this.LoadEditableTaskAsync(id, cancellationToken);
        await this.taskRepository.DeleteAsync(entity, cancellationToken);
    }

    private static TodoTaskStatus[] GetStatuses(TaskStatusFilter statusFilter)
    {
        return statusFilter switch
        {
            TaskStatusFilter.Active => new[] { TodoTaskStatus.NotStarted, TodoTaskStatus.InProgress },
            TaskStatusFilter.NotStarted => new[] { TodoTaskStatus.NotStarted },
            TaskStatusFilter.InProgress => new[] { TodoTaskStatus.InProgress },
            TaskStatusFilter.Completed => new[] { TodoTaskStatus.Completed },
            TaskStatusFilter.All => new[] { TodoTaskStatus.NotStarted, TodoTaskStatus.InProgress, TodoTaskStatus.Completed },
            _ => throw new ArgumentOutOfRangeException(nameof(statusFilter), statusFilter, "Unknown status filter."),
        };
    }

    private TodoTask ToModel(TodoTaskEntity entity, TodoListEntity list, TodoListAccess access)
    {
        var today = DateOnly.FromDateTime(this.timeProvider.GetUtcNow().UtcDateTime);
        var canEdit = access >= EditTasksAccess;
        return new TodoTask
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            CreatedDate = entity.CreatedDate,
            DueDate = entity.DueDate,
            Status = entity.Status,
            AssigneeId = entity.AssigneeId,
            AssigneeName = this.users.GetDisplayName(entity.AssigneeId),
            TodoListId = list.Id,
            TodoListTitle = list.Title,
            IsOverdue = TodoTask.CheckOverdue(entity.DueDate, entity.Status, today),
            CanEdit = canEdit,
            CanChangeStatus = canEdit || this.IsAssignedToCurrentUser(entity),
        };
    }

    private bool IsAssignedToCurrentUser(TodoTaskEntity entity)
    {
        return string.Equals(entity.AssigneeId, this.currentUser.UserId, StringComparison.Ordinal);
    }

    private async Task<(TodoListEntity List, TodoListAccess Access)> LoadListAsync(int todoListId, TodoListAccess requiredAccess, CancellationToken cancellationToken)
    {
        var list = await this.listRepository.GetByIdAsync(todoListId, cancellationToken)
            ?? throw new EntityNotFoundException($"The to-do list with ID {todoListId} does not exist.");

        var access = TodoListAccessRules.GetAccess(list, this.currentUser.UserId);
        if (access < requiredAccess)
        {
            throw new AccessDeniedException($"The current user is not allowed to perform this operation on the to-do list with ID {todoListId}.");
        }

        return (list, access);
    }

    private async Task<TodoTaskEntity> LoadTaskAsync(int id, CancellationToken cancellationToken)
    {
        return await this.taskRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException($"The task with ID {id} does not exist.");
    }

    private async Task<TodoTaskEntity> LoadEditableTaskAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await this.LoadTaskAsync(id, cancellationToken);
        if (TodoListAccessRules.GetAccess(entity.TodoList!, this.currentUser.UserId) < EditTasksAccess)
        {
            throw new AccessDeniedException($"The current user is not allowed to edit the task with ID {id}.");
        }

        return entity;
    }
}
