namespace VAS.Core.Results;

/// <summary>
/// Výsledek validace Governance — specializace Resultu.
/// </summary>
public sealed class ValidationResult : Result
{
    private ValidationResult(bool isSuccess, IEnumerable<Error>? errors) : base(isSuccess, errors) { }

    public static new ValidationResult Success() => new(true, null);
    public static new ValidationResult Failure(params Error[] errors) => new(false, errors);
    public static new ValidationResult Failure(IEnumerable<Error> errors) => new(false, errors);
}