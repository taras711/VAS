using VAS.Core.Results;

namespace VAS.Commands;

/// <summary>
/// Výsledek exekuce commandu.
/// </summary>
public class CommandResult
{
    public bool IsSuccess { get; }
    public IReadOnlyList<Error> Errors { get; }
    public object? Data { get; }

    protected CommandResult(bool isSuccess, IEnumerable<Error>? errors, object? data)
    {
        IsSuccess = isSuccess;
        Errors = errors?.ToList() ?? new List<Error>();
        Data = data;
    }

    public static CommandResult Success(object? data = null) => new(true, null, data);
    public static CommandResult Failure(params Error[] errors) => new(false, errors, null);
    public static CommandResult Failure(IEnumerable<Error> errors) => new(false, errors, null);
}

/// <summary>
/// Výsledek commandu s konkrétním typem dat.
/// </summary>
public class CommandResult<TResult> : CommandResult
{
    public new TResult? Data { get; }

    protected CommandResult(bool isSuccess, IEnumerable<Error>? errors, TResult? data) : base(isSuccess, errors, data)
    {
        Data = data;
    }

    public static CommandResult<TResult> Success(TResult data) => new(true, null, data);
    public static new CommandResult<TResult> Failure(params Error[] errors) => new(false, errors, default);
    public static new CommandResult<TResult> Failure(IEnumerable<Error> errors) => new(false, errors, default);
}