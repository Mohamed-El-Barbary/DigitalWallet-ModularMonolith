namespace Modules.Common.Domain.Results;

public sealed partial class Result : IResult
{
    private Result(bool isSuccess, List<Error>? errors = null)
    {
        if (isSuccess && errors is { Count: > 0 })
        {
            throw new InvalidOperationException("A successful result cannot contain errors.");
        }

        if (!isSuccess)
        {
            ArgumentNullException.ThrowIfNull(errors);

            if (errors.Count == 0)
            {
                throw new ArgumentException("A failed result must contain at least one error.", nameof(errors));
            }
        }

        IsSuccess = isSuccess;

        Errors = errors is null
            ? []
            : Array.AsReadOnly(errors.ToArray());
    }

    public bool IsSuccess { get; }
    public bool IsError => !IsSuccess;
    public IReadOnlyList<Error> Errors { get; } = [];
    public Error FirstError =>
        IsError
            ? Errors[0]
            : throw new InvalidOperationException(
                "The FirstError property cannot be accessed on a successful result.");
}

public sealed partial class Result<TValue> : IResult<TValue>
{
    private readonly TValue? _value = default;

    private Result(TValue value)
    {
        if (value is null)
            throw new ArgumentNullException(nameof(value));

        _value = value;
    }

    private Result(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        Errors = [error];
    }

    private Result(List<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        if (errors.Count == 0)
            throw new ArgumentException("Cannot create an Result<TValue> from an empty collection of errors. Provide at least one error.", nameof(errors));

        Errors = Array.AsReadOnly(errors.ToArray());
    }

    public bool IsSuccess => Errors.Count == 0;
    public bool IsError => Errors.Count > 0;
    public IReadOnlyList<Error> Errors { get; } = [];

    public TValue? Value
    {
        get
        {
            if (IsError)
                throw new InvalidOperationException("The Value property cannot be accessed when Errors property is not empty. Check IsSuccess or IsError before accessing the Value.");

            return _value;
        }
    }

    public Error FirstError
    {
        get
        {
            if (!IsError)
                throw new InvalidOperationException("The FirstError property cannot be accessed when Errors property is empty. Check IsError before accessing FirstError.");

            return Errors[0];
        }
    }
}
