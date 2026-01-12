namespace VentaDirecta.Application.Results;

public record Result
{
    public bool IsSuccess { get; init; }
    public string? Error { get; init; }

    protected Result(bool isSuccess, string? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, null);
    public static Result Fail(string error) => new(false, error);
}

public record Result<T> : Result
{
    public T? Value { get; init; }

    protected Result(bool isSuccess, T? value, string? error)
        : base(isSuccess, error)
    {
        Value = value;
    }

    public static Result<T> Success(T value) => new(true, value, null);
    public static new Result<T> Fail(string error) => new(false, default, error);
}