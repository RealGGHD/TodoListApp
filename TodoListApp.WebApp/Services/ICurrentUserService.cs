namespace TodoListApp.WebApp.Services;

/// <summary>
/// Provides the identifier of the user who sends the current request.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Gets the identifier of the current user.
    /// </summary>
    string UserId { get; }
}
