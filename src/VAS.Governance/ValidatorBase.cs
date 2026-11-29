using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Abstraktní základ pro governance validátora.
/// Validátor spouští sadu kontrol a agreguje jejich výsledky.
/// </summary>
public abstract class ValidatorBase : IValidator
{
    public string ValidatorId { get; }
    public string Name { get; }
    public abstract IEnumerable<ICheck> Checks { get; }

    protected ValidatorBase(string validatorId, string name)
    {
        ValidatorId = validatorId ?? throw new ArgumentNullException(nameof(validatorId));
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    public virtual async Task<ValidationResult> ValidateAsync(object context, CancellationToken ct = default)
    {
        var violations = new List<Error>();
        foreach (var check in Checks)
        {
            ct.ThrowIfCancellationRequested();
            var result = await check.EvaluateAsync(context, ct);
            if (!result.IsSuccess)
                violations.AddRange(result.Errors);
        }

        return violations.Any() ? ValidationResult.Failure(violations) : ValidationResult.Success();
    }
}

/// <summary>
/// Typový validátor pro konkrétní typ kontextu.
/// </summary>
public abstract class ValidatorBase<TContext> : ValidatorBase, IValidator<TContext>
{
    protected ValidatorBase(string validatorId, string name) : base(validatorId, name) { }

    public new Task<ValidationResult> ValidateAsync(TContext context, CancellationToken ct = default)
    {
        return ValidateAsync((object)context, ct);
    }
}