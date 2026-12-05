using TodoListApp.WebApp.Services.Models;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Looks up the demo users listed in the application settings.
/// </summary>
/// <remarks>
/// A temporary replacement for the ASP.NET Core Identity user store until users can sign in (EP07).
/// </remarks>
public class DemoUserDirectory : IUserDirectory
{
    /// <summary>
    /// The configuration section that lists the demo users.
    /// </summary>
    public const string SectionName = "DemoUsers";

    private readonly Dictionary<string, string> names;

    /// <summary>
    /// Initializes a new instance of the <see cref="DemoUserDirectory"/> class.
    /// </summary>
    /// <param name="configuration">The application configuration.</param>
    public DemoUserDirectory(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        this.names = configuration.GetSection(SectionName)
            .GetChildren()
            .Select(user => (Id: user["Id"], Name: user["Name"]))
            .Where(user => !string.IsNullOrWhiteSpace(user.Id))
            .ToDictionary(user => user.Id ?? string.Empty, user => user.Name ?? user.Id ?? string.Empty, StringComparer.Ordinal);
    }

    /// <inheritdoc/>
    public string GetDisplayName(string userId)
    {
        return this.names.TryGetValue(userId, out var name) ? name : "Unknown user";
    }

    /// <inheritdoc/>
    public IReadOnlyList<UserInfo> GetUsers(IEnumerable<string> userIds)
    {
        ArgumentNullException.ThrowIfNull(userIds);

        return userIds.Select(id => new UserInfo(id, this.GetDisplayName(id))).ToList();
    }
}
