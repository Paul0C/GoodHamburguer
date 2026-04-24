namespace GoodHamburguer.Models;

public class ApiError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class ApiResult<T>
{
    public bool IsSuccess { get; set; }
    public ApiError? Error { get; set; }
    public T? Value { get; set; }
}
