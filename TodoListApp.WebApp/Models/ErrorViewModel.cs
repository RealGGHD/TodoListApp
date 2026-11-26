namespace TodoListApp.WebApp.Models;

/// <summary>
/// The model of the error page.
/// </summary>
public class ErrorViewModel
{
    /// <summary>
    /// Gets or sets the identifier of the failed request.
    /// </summary>
    public string? RequestId { get; set; }

    /// <summary>
    /// Gets a value indicating whether the request identifier should be shown.
    /// </summary>
    public bool ShowRequestId => !string.IsNullOrEmpty(this.RequestId);
}
