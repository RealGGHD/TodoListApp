using TodoListApp.WebApp.Services.Models;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Looks up the users of the application.
/// </summary>
public interface IUserDirectory
{
    /// <summary>
    /// Gets the name to show for a user.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <returns>The user name, or a placeholder if the user is unknown.</returns>
    string GetDisplayName(string userId);

    /// <summary>
    /// Gets the users with the given identifiers.
    /// </summary>
    /// <param name="userIds">The user identifiers.</param>
    /// <returns>The users, in the order of <paramref name="userIds"/>.</returns>
    IReadOnlyList<UserInfo> GetUsers(IEnumerable<string> userIds);
}
