namespace LardsjTech.Api.Result;

public record ApiResult(bool Success, string Message, object? Data = null)
{
    public static ApiResult Ok(string message = "Operation completed successfully.", object? data = null)
        => new(true, message, data);
    public static ApiResult Error(string message , object? data = null)
        => new(false, message, data);

}
