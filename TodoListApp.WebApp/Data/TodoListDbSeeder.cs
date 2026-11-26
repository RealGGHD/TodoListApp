using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Data.Entities;

namespace TodoListApp.WebApp.Data;

/// <summary>
/// Adds the initial data to the database model.
/// </summary>
/// <remarks>
/// All values are constants: seed data must not change between builds,
/// otherwise every new migration would try to update the seeded rows.
/// </remarks>
internal static class TodoListDbSeeder
{
    /// <summary>
    /// The identifier of the first demo user.
    /// </summary>
    public const string AliceId = "7c9e6679-7425-40de-944b-e07fc1f90ae7";

    /// <summary>
    /// The identifier of the second demo user.
    /// </summary>
    public const string BobId = "9b2d4c3e-1f5a-4b8c-9d7e-2a6f8e1c3b5d";

    /// <summary>
    /// The identifier of the third demo user.
    /// </summary>
    public const string CarolId = "3f1e2d4c-5b6a-4798-8a1b-c2d3e4f5a6b7";

    /// <summary>
    /// Adds the initial data for all entities to the model.
    /// </summary>
    /// <param name="modelBuilder">The model builder.</param>
    public static void Seed(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        _ = modelBuilder.Entity<TodoListEntity>().HasData(
            new TodoListEntity { Id = 1, Title = "Work", Description = "Tasks related to my job.", OwnerId = AliceId },
            new TodoListEntity { Id = 2, Title = "Home", Description = "Household chores and errands.", OwnerId = AliceId },
            new TodoListEntity { Id = 3, Title = "Study", Description = "University assignments.", OwnerId = BobId });

        _ = modelBuilder.Entity<TodoListShareEntity>().HasData(
            new TodoListShareEntity { TodoListId = 1, UserId = BobId, Role = TodoListRole.Editor },
            new TodoListShareEntity { TodoListId = 2, UserId = CarolId, Role = TodoListRole.Viewer },
            new TodoListShareEntity { TodoListId = 3, UserId = AliceId, Role = TodoListRole.Viewer });

        _ = modelBuilder.Entity<TodoTaskEntity>().HasData(
            new TodoTaskEntity
            {
                Id = 1,
                Title = "Prepare quarterly report",
                Description = "Collect sales figures and build charts.",
                CreatedDate = new DateTime(2026, 11, 1, 9, 0, 0, DateTimeKind.Utc),
                DueDate = new DateTime(2026, 11, 20, 18, 0, 0, DateTimeKind.Utc),
                Status = TodoTaskStatus.InProgress,
                AssigneeId = AliceId,
                TodoListId = 1,
            },
            new TodoTaskEntity
            {
                Id = 2,
                Title = "Review pull requests",
                Description = "Review open pull requests from the team.",
                CreatedDate = new DateTime(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc),
                DueDate = new DateTime(2026, 12, 5, 18, 0, 0, DateTimeKind.Utc),
                Status = TodoTaskStatus.NotStarted,
                AssigneeId = BobId,
                TodoListId = 1,
            },
            new TodoTaskEntity
            {
                Id = 3,
                Title = "Buy groceries",
                Description = "Milk, bread, eggs, vegetables.",
                CreatedDate = new DateTime(2026, 11, 3, 8, 30, 0, DateTimeKind.Utc),
                DueDate = new DateTime(2026, 11, 4, 20, 0, 0, DateTimeKind.Utc),
                Status = TodoTaskStatus.Completed,
                AssigneeId = AliceId,
                TodoListId = 2,
            },
            new TodoTaskEntity
            {
                Id = 4,
                Title = "Fix the kitchen tap",
                Description = null,
                CreatedDate = new DateTime(2026, 11, 5, 19, 0, 0, DateTimeKind.Utc),
                DueDate = null,
                Status = TodoTaskStatus.NotStarted,
                AssigneeId = AliceId,
                TodoListId = 2,
            },
            new TodoTaskEntity
            {
                Id = 5,
                Title = "Finish ASP.NET Core checkup",
                Description = "Project setup and Entity Framework configuration.",
                CreatedDate = new DateTime(2026, 11, 10, 12, 0, 0, DateTimeKind.Utc),
                DueDate = new DateTime(2026, 11, 21, 11, 30, 0, DateTimeKind.Utc),
                Status = TodoTaskStatus.InProgress,
                AssigneeId = BobId,
                TodoListId = 3,
            },
            new TodoTaskEntity
            {
                Id = 6,
                Title = "Read EF Core documentation",
                Description = "Migrations and data seeding chapters.",
                CreatedDate = new DateTime(2026, 11, 11, 15, 0, 0, DateTimeKind.Utc),
                DueDate = new DateTime(2026, 12, 15, 23, 0, 0, DateTimeKind.Utc),
                Status = TodoTaskStatus.NotStarted,
                AssigneeId = BobId,
                TodoListId = 3,
            });

        _ = modelBuilder.Entity<TagEntity>().HasData(
            new TagEntity { Id = 1, Name = "urgent" },
            new TagEntity { Id = 2, Name = "work" },
            new TagEntity { Id = 3, Name = "home" },
            new TagEntity { Id = 4, Name = "study" });

        _ = modelBuilder.Entity<TaskTagEntity>().HasData(
            new TaskTagEntity { TaskId = 1, TagId = 1 },
            new TaskTagEntity { TaskId = 1, TagId = 2 },
            new TaskTagEntity { TaskId = 2, TagId = 2 },
            new TaskTagEntity { TaskId = 3, TagId = 3 },
            new TaskTagEntity { TaskId = 4, TagId = 3 },
            new TaskTagEntity { TaskId = 5, TagId = 1 },
            new TaskTagEntity { TaskId = 5, TagId = 4 },
            new TaskTagEntity { TaskId = 6, TagId = 4 });

        _ = modelBuilder.Entity<CommentEntity>().HasData(
            new CommentEntity
            {
                Id = 1,
                Text = "Sales data for October is still missing.",
                CreatedDate = new DateTime(2026, 11, 3, 11, 0, 0, DateTimeKind.Utc),
                AuthorId = AliceId,
                TaskId = 1,
            },
            new CommentEntity
            {
                Id = 2,
                Text = "I can help with the charts.",
                CreatedDate = new DateTime(2026, 11, 4, 14, 0, 0, DateTimeKind.Utc),
                AuthorId = BobId,
                TaskId = 1,
            },
            new CommentEntity
            {
                Id = 3,
                Text = "Don't forget the oat milk.",
                CreatedDate = new DateTime(2026, 11, 3, 9, 0, 0, DateTimeKind.Utc),
                AuthorId = AliceId,
                TaskId = 3,
            },
            new CommentEntity
            {
                Id = 4,
                Text = "Migration is created, seed is next.",
                CreatedDate = new DateTime(2026, 11, 15, 16, 0, 0, DateTimeKind.Utc),
                AuthorId = BobId,
                TaskId = 5,
            });
    }
}
