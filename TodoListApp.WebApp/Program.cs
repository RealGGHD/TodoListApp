using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Data;
using TodoListApp.WebApp.Data.Repositories;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp;

/// <summary>
/// The entry point of the to-do list web application.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Configures and runs the web application.
    /// </summary>
    /// <param name="args">The command-line arguments.</param>
    /// <returns>A task that represents the lifetime of the application.</returns>
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        _ = builder.Services.AddControllersWithViews();

        _ = builder.Services.AddDbContext<TodoListDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("TodoListDb")));

        _ = builder.Services.AddScoped<ITodoListRepository, TodoListRepository>();
        _ = builder.Services.AddSingleton<ICurrentUserService, DemoCurrentUserService>();
        _ = builder.Services.AddScoped<ITodoListDatabaseService, TodoListDatabaseService>();
        _ = builder.Services.AddScoped<ITodoTaskRepository, TodoTaskRepository>();
        _ = builder.Services.AddScoped<ITodoTaskDatabaseService, TodoTaskDatabaseService>();
        _ = builder.Services.AddSingleton<IUserDirectory, DemoUserDirectory>();
        _ = builder.Services.AddSingleton(TimeProvider.System);

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            _ = app.UseExceptionHandler("/Home/Error");

            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            _ = app.UseHsts();
        }

        _ = app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");
        _ = app.UseHttpsRedirection();
        _ = app.UseRouting();

        _ = app.UseAuthorization();

        _ = app.MapStaticAssets();

        _ = app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        await app.RunAsync();
    }
}
