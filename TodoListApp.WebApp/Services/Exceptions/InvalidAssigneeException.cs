namespace TodoListApp.WebApp.Services.Exceptions;

/// <summary>
/// The exception that is thrown when a task is assigned to a user who cannot see its to-do list.
/// </summary>
public class InvalidAssigneeException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidAssigneeException"/> class.
    /// </summary>
    public InvalidAssigneeException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidAssigneeException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public InvalidAssigneeException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidAssigneeException"/> class with a specified error message
    /// and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public InvalidAssigneeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
