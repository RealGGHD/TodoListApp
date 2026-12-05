using TodoListApp.WebApp.Data.Entities;
using TodoListApp.WebApp.Services.Models;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Decides what a user may do with a to-do list and its tasks.
/// </summary>
internal static class TodoListAccessRules
{
    /// <summary>
    /// Determines the access a user has to a to-do list.
    /// </summary>
    /// <param name="entity">The to-do list with its shares loaded.</param>
    /// <param name="userId">The user identifier.</param>
    /// <returns>The access the user has to the to-do list.</returns>
    public static TodoListAccess GetAccess(TodoListEntity entity, string userId)
    {
        // The owner check goes first: an owner keeps full rights even if a share row names them too.
        if (string.Equals(entity.OwnerId, userId, StringComparison.Ordinal))
        {
            return TodoListAccess.Owner;
        }

        var share = entity.Shares.FirstOrDefault(s => string.Equals(s.UserId, userId, StringComparison.Ordinal));
        if (share is null)
        {
            return TodoListAccess.None;
        }

        return share.Role switch
        {
            TodoListRole.Editor => TodoListAccess.Editor,
            TodoListRole.Viewer => TodoListAccess.Viewer,
            _ => TodoListAccess.None,
        };
    }

    /// <summary>
    /// Gets the identifiers of all users who can see a to-do list: its owner and the users it is shared with.
    /// </summary>
    /// <param name="entity">The to-do list with its shares loaded.</param>
    /// <returns>The user identifiers, the owner first.</returns>
    public static IReadOnlyList<string> GetMemberIds(TodoListEntity entity)
    {
        return entity.Shares
            .Select(s => s.UserId)
            .Where(id => !string.Equals(id, entity.OwnerId, StringComparison.Ordinal))
            .Prepend(entity.OwnerId)
            .ToList();
    }
}
