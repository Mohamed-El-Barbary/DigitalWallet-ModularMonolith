namespace Modules.Common.Domain.Results;

public interface IResult
{
    IReadOnlyList<Error> Errors { get; }
    bool IsSuccess { get; }
    bool IsError { get; }
}

public interface IResult<out TValue> : IResult
{
    TValue? Value { get; }
}
