namespace Modules.Common.Domain.Results;

public sealed partial class Result : IResult
{
    public static Result Success()
        => new(true);
    public static Result Failure(Error error)
        => new(false, [error]);
    public static Result Failure(List<Error> errors)
        => new(false, errors);
    public static implicit operator Result(Error error)
        => Failure(error);
    public static implicit operator Result(List<Error> errors)
        => Failure(errors);
    public static implicit operator Result(Error[] errors)
        => Failure(errors.ToList());
}

public sealed partial class Result<TValue> : IResult<TValue>
{
    public static implicit operator Result<TValue>(TValue value) => new(value);
    public static implicit operator Result<TValue>(Error error) => new(error);
    public static implicit operator Result<TValue>(List<Error> errors) => new(errors);
    public static implicit operator Result<TValue>(Error[] errors) => new([.. errors]);
}
