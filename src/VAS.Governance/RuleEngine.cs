using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Výchozí implementace governance enginu. Sekvenčně vyhodnocuje pravidla a sbírá porušení.
/// </summary>
public sealed class RuleEngine : IRuleEngine
{
    public async Task<ValidationResult> EvaluateAsync(IEnumerable<IRule> rules, object context, CancellationToken ct = default)
    {
        var violations = new List<Error>();
        foreach (var rule in rules)
        {
            ct.ThrowIfCancellationRequested();
            var result = await rule.EvaluateAsync(context, ct);
            if (!result.IsSuccess)
            {
                violations.AddRange(result.Errors);
            }
        }
        return violations.Any() ? ValidationResult.Failure(violations) : ValidationResult.Success();
    }
}