namespace SmartCollaboration.Application.DTOs.Response;

public class ApiResponse<T>
{
    public int Code { get; set; } = 200;
    public string Message { get; set; } = "操作成功";
    public T? Data { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static ApiResponse<T> Ok(T data, string message = "操作成功")
        => new() { Code = 200, Message = message, Data = data };

    public static ApiResponse<T> Fail(int code, string message)
        => new() { Code = code, Message = message };
}

public class ApiResponse
{
    public int Code { get; set; } = 200;
    public string Message { get; set; } = "操作成功";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static ApiResponse Ok(string message = "操作成功")
        => new() { Code = 200, Message = message };

    public static ApiResponse Fail(int code, string message)
        => new() { Code = code, Message = message };
}
