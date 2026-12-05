using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Serves the landing page and the general pages of the application.
/// </summary>
public class HomeController : Controller
{
    /// <summary>
    /// Shows the landing page.
    /// </summary>
    /// <returns>The landing page view.</returns>
    [HttpGet]
    public IActionResult Index()
    {
        return this.View();
    }

    /// <summary>
    /// Shows the privacy policy page.
    /// </summary>
    /// <returns>The privacy page view.</returns>
    [HttpGet]
    public IActionResult Privacy()
    {
        return this.View();
    }

    /// <summary>
    /// Shows a friendly page for an HTTP error status code, such as 404 or 403.
    /// </summary>
    /// <param name="code">The HTTP status code.</param>
    /// <remarks>Accepts POST too, because the status code pages middleware re-executes the original request method.</remarks>
    [HttpGet]
    [HttpPost]
    [SuppressMessage("Security", "CA5391:Use antiforgery tokens in ASP.NET Core MVC controllers", Justification = "A read-only error page that the middleware re-executes with the original request method; it changes no state.")]
    public IActionResult HttpStatus(int code)
    {
        if (code < StatusCodes.Status400BadRequest || code > 599)
        {
            code = StatusCodes.Status404NotFound;
        }

        this.Response.StatusCode = code;
        return this.View(code);
    }

    /// <summary>
    /// Shows the error page.
    /// </summary>
    /// <returns>The error page view.</returns>
    /// <remarks>Accepts POST too, because the exception handler middleware re-executes the original request method.</remarks>
    [HttpGet]
    [HttpPost]
    [SuppressMessage("Security", "CA5391:Use antiforgery tokens in ASP.NET Core MVC controllers", Justification = "A read-only error page that the middleware re-executes with the original request method; it changes no state.")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}
