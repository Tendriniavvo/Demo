namespace Demo.WebAPI.Common;

public record ApiResponse<T>(bool Success, string? Message, T? Data);

public static class ApiResponse
{
    public static ApiResponse<T> Ok<T>(T data, string? message = null)
        => new(true, message, data);

    public static ApiResponse<object> Ok(string? message = null)
        => new(true, message, null);

    public static ApiResponse<T> Fail<T>(string message)
        => new(false, message, default);

    public static ApiResponse<object> Fail(string message)
        => new(false, message, null);
}
