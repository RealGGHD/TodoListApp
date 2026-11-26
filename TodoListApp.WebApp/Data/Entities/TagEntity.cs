namespace TodoListApp.WebApp.Data.Entities;

/// <summary>
/// Represents a text label that can be added to tasks.
/// </summary>
public class TagEntity
{
    /// <summary>
    /// Gets or sets the tag identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the tag name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets the links between the tag and the tasks it is added to.
    /// </summary>
    public ICollection<TaskTagEntity> TaskTags { get; } = new List<TaskTagEntity>();
}
