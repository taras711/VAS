using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Governance pravidlo — vyhodnocuje kontext a vrací porušení (ValidationResult).
/// Každá modifikace musí před perzistencí projít všemi aktivními pravidly.
/// </summary>
public interface IRule
{
    string RuleId { get; }
    string Name { get; }
    Task<ValidationResult> EvaluateAsync(object context, CancellationToken ct = default);
}

/// <summary>
/// Typové governance pravidlo pro konkrétní typ kontextu.
/// </summary>
public interface IRule<in TContext> : IRule
{
    Task<ValidationResult> EvaluateAsync(TContext context, CancellationToken ct = default);
}