namespace HotelListing.API.Common.Results;

public readonly record struct Error (string Code, string Description)
{
    public static readonly Error Node = new ("", "");
    public bool IsNode => string.IsNullOrWhiteSpace(Code);
}

public readonly record struct Result
{
    public bool IsSucces { get; }
    public Error[] Errors { get; }

    private Result(bool isSucces, Error[] errors)
        => (IsSucces, Errors)  = (isSucces, errors);

    public static Result Success() => new(true, []);
    public static Result Failure(params Error[] errors) => new(false, errors);
    public static Result NotFound(params Error[] errors) => new(false, errors);
    public static Result BadRequest(params Error[] errors) => new(false, errors);

    public static Result Combine(params Result[] results)
        => results.Any(r => !r.IsSucces)
            ? Failure(results.Where(r => !r.IsSucces).SelectMany(r => r.Errors).ToArray())
            : Success();
}

public readonly record struct Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public Error[] Errors { get; }

    private Result(bool isSuccess, T? value, Error[] Errors)
        => (isSuccess, value, Errors) = (isSuccess, value, Errors);

    public static Result<T> Success(T value) => new(true, value, []);
    public static Result<T> Failure(params Error[] errors) => new(false, default, errors);
    public static Result<T> NotFound() => new(false, default, []);
    public static Result<T> BadRequest() => new(false, default, []);
    public static Result<T> BadRequest(params Error[] errors) => new Result<T>(false, default, errors);

    public Result<K> Map<K>(Func<T, K> map)
        => IsSuccess ? Result<K>.Success(map(Value!)) : Result<K>.Failure(Errors);
    public Result<K> Bind<K>(Func<T, Result<K>> next)
        => IsSuccess ? next(Value!) : Result<K>.Failure(Errors);
    public Result<T> Ensure(Func<T, bool> predicate, Error error)
        => IsSuccess && predicate(Value!) ? Failure(error) : this;
}