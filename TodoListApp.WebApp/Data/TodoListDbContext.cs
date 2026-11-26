using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Data.Entities;

namespace TodoListApp.WebApp.Data;

/// <summary>
/// The Entity Framework Core database context of the to-do list application.
/// </summary>
public class TodoListDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListDbContext"/> class.
    /// </summary>
    /// <param name="options">The options to be used by the context.</param>
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Gets the to-do lists.
    /// </summary>
    public DbSet<TodoListEntity> TodoLists => this.Set<TodoListEntity>();

    /// <summary>
    /// Gets the to-do lists shared with other users.
    /// </summary>
    public DbSet<TodoListShareEntity> TodoListShares => this.Set<TodoListShareEntity>();

    /// <summary>
    /// Gets the tasks.
    /// </summary>
    public DbSet<TodoTaskEntity> Tasks => this.Set<TodoTaskEntity>();

    /// <summary>
    /// Gets the tags.
    /// </summary>
    public DbSet<TagEntity> Tags => this.Set<TagEntity>();

    /// <summary>
    /// Gets the links between tasks and tags.
    /// </summary>
    public DbSet<TaskTagEntity> TaskTags => this.Set<TaskTagEntity>();

    /// <summary>
    /// Gets the comments.
    /// </summary>
    public DbSet<CommentEntity> Comments => this.Set<CommentEntity>();

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        base.OnModelCreating(modelBuilder);

        _ = modelBuilder.Entity<TodoListEntity>(entity =>
        {
            _ = entity.ToTable("TodoLists");
            _ = entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
            _ = entity.Property(e => e.Description).HasMaxLength(500);
            _ = entity.Property(e => e.OwnerId).IsRequired().HasMaxLength(450);
            _ = entity.HasIndex(e => e.OwnerId);
        });

        _ = modelBuilder.Entity<TodoListShareEntity>(entity =>
        {
            _ = entity.ToTable("TodoListShares");
            _ = entity.HasKey(e => new { e.TodoListId, e.UserId });
            _ = entity.Property(e => e.UserId).HasMaxLength(450);
            _ = entity.Property(e => e.Role).HasConversion<string>().HasMaxLength(20);
            _ = entity.HasIndex(e => e.UserId);

            _ = entity.HasOne(e => e.TodoList)
                .WithMany(l => l.Shares)
                .HasForeignKey(e => e.TodoListId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        _ = modelBuilder.Entity<TodoTaskEntity>(entity =>
        {
            _ = entity.ToTable("Tasks");
            _ = entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            _ = entity.Property(e => e.Description).HasMaxLength(1000);
            _ = entity.Property(e => e.AssigneeId).IsRequired().HasMaxLength(450);
            _ = entity.HasIndex(e => e.AssigneeId);
            _ = entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);

            _ = entity.HasOne(e => e.TodoList)
                .WithMany(l => l.Tasks)
                .HasForeignKey(e => e.TodoListId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        _ = modelBuilder.Entity<TagEntity>(entity =>
        {
            _ = entity.ToTable("Tags");
            _ = entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            _ = entity.HasIndex(e => e.Name).IsUnique();
        });

        _ = modelBuilder.Entity<TaskTagEntity>(entity =>
        {
            _ = entity.ToTable("TaskTags");
            _ = entity.HasKey(e => new { e.TaskId, e.TagId });

            _ = entity.HasOne(e => e.Task)
                .WithMany(t => t.TaskTags)
                .HasForeignKey(e => e.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            _ = entity.HasOne(e => e.Tag)
                .WithMany(t => t.TaskTags)
                .HasForeignKey(e => e.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        _ = modelBuilder.Entity<CommentEntity>(entity =>
        {
            _ = entity.ToTable("Comments");
            _ = entity.Property(e => e.Text).IsRequired().HasMaxLength(1000);
            _ = entity.Property(e => e.AuthorId).IsRequired().HasMaxLength(450);

            _ = entity.HasOne(e => e.Task)
                .WithMany(t => t.Comments)
                .HasForeignKey(e => e.TaskId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        TodoListDbSeeder.Seed(modelBuilder);
    }
}
