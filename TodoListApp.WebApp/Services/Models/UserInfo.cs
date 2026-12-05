namespace TodoListApp.WebApp.Services.Models;

/// <summary>
/// Represents a user of the application.
/// </summary>
public class UserInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UserInfo"/> class.
    /// </summary>
    /// <param name="id">The user identifier.</param>
    /// <param name="name">The name to show for the user.</param>
    public UserInfo(string id, string name)
    {
        this.Id = id;
        this.Name = name;
    }

    /// <summary>
    /// Gets the user identifier.
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Gets the name to show for the user.
    /// </summary>
    public string Name { get; }
}
