using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Abstraktní základ pro governance politiku dle specifikace 14_Governance_System.md.
/// Politika seskupuje související pravidla a poskytuje jednotné rozhraní pro jejich vyhodnocení.
/// </summary>
public abstract class PolicyBase : IPolicy
{
    public string PolicyId { get; }
    public string Name { get; }
    public string Description { get; }
    public bool IsEnabled { get; protected set; } = true;
    public abstract IEnumerable<IRule> Rules { get; }

    protected PolicyBase(string policyId, string name, string description = "")
    {
        PolicyId = policyId ?? throw new ArgumentNullException(nameof(policyId));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? string.Empty;
    }

    public virtual async Task<ValidationResult> EvaluateAsync(object context, CancellationToken ct = default)
    {
        if (!IsEnabled)
            return ValidationResult.Success();

        var violations = new List<Error>();
        foreach (var rule in Rules)
        {
            ct.ThrowIfCancellationRequested();
            var result = await rule.EvaluateAsync(context, ct);
            if (!result.IsSuccess)
                violations.AddRange(result.Errors);
        }

        return violations.Any() ? ValidationResult.Failure(violations) : ValidationResult.Success();
    }
}