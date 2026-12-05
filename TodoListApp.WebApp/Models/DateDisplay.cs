using System.Globalization;

namespace TodoListApp.WebApp.Models;

/// <summary>
/// Formats dates for the views.
/// </summary>
public static class DateDisplay
{
    /// <summary>
    /// Formats a date as day, short month name and year, such as "5 Dec 2026".
    /// </summary>
    /// <param name="date">The date to format.</param>
    /// <returns>The formatted date, or a dash if there is no date.</returns>
    public static string Format(DateTime? date)
    {
        return date.HasValue ? date.Value.ToString("d MMM yyyy", CultureInfo.InvariantCulture) : "—";
    }
}
