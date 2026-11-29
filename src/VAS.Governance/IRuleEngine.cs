using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Governance engine — spouští sadu pravidel nad kontextem a agreguje výsledky.
/// </summary>
public interface IRuleEngine
{
    Task<ValidationResult> EvaluateAsync(IEnumerable<IRule> rules, object context, CancellationToken ct = default);
}