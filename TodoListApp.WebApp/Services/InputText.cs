namespace TodoListApp.WebApp.Services;

/// <summary>
/// Cleans up the text that users enter in forms.
/// </summary>
internal static class InputText
{
    /// <summary>
    /// Trims an optional text and turns blank text into <see langword="null"/>.
    /// </summary>
    /// <param name="text">The entered text.</param>
    /// <returns>The trimmed text, or <see langword="null"/> if nothing was entered.</returns>
    public static string? NormalizeOptional(string? text)
    {
        return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
    }
}
