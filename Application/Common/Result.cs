using System;

namespace Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string Message { get; private set; } = string.Empty;
    public ErrorType ErrorType { get; private set; } = ErrorType.None;
    public List<string> Errors { get; private set; } = new();


    public static Result<T> Success(T data, string message = "Success")
    {
        return new Result<T>
        {
            IsSuccess = true,
            Data = data,
            Message = message,
            ErrorType = ErrorType.None
        };
    }

    public static Result<T> Failure(
        string message,
        ErrorType errorType = ErrorType.Failure,
        List<string>? errors = null)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Data = default,
            Message = message,
            ErrorType = errorType,
            Errors = errors ?? new List<string>()
        };
    }

    public static Result<T> ValidationFailure(string message, List<string>? errors = null)
    {
        return Failure(message, ErrorType.Validation, errors);
    }

    public static Result<T> NotFound(string message)
    {
        return Failure(message, ErrorType.NotFound);
    }

    public static Result<T> Unauthorized(string message)
    {
        return Failure(message, ErrorType.Unauthorized);
    }

    public static Result<T> Forbidden(string message)
    {
        return Failure(message, ErrorType.Forbidden);
    }

    public static Result<T> Conflict(string message)
    {
        return Failure(message, ErrorType.Conflict);
    }
}