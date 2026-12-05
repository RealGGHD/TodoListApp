namespace TodoListApp.WebApp.Services;

/// <summary>
/// Treats every request as sent by the demo user from the application settings.
/// </summary>
/// <remarks>
/// A temporary replacement for ASP.NET Core Identity until users can sign in (EP07).
/// </remarks>
public class DemoCurrentUserService : ICurrentUserService
{
    /// <summary>
    /// The configuration key of the demo user identifier.
    /// </summary>
    public const string UserIdKey = "DemoUser:UserId";

    /// <summary>
    /// Initializes a new instance of the <see cref="DemoCurrentUserService"/> class.
    /// </summary>
    /// <param name="configuration">The application configuration.</param>
    public DemoCurrentUserService(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var userId = configuration[UserIdKey];
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException($"The '{UserIdKey}' setting is missing from the application settings.");
        }

        this.UserId = userId;
    }

    /// <inheritdoc/>
    public string UserId { get; }
}
