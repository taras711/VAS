using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Abstraktní základ pro governance pravidla dle specifikace 14_Governance_System.md.
/// Každé pravidlo obsahuje RuleId, Name, Category, Severity a vyhodnocovací logiku.
/// </summary>
public abstract class RuleBase : IRule
{
    public string RuleId { get; }
    public string Name { get; }
    public RuleCategory Category { get; }
    public ErrorSeverity Severity { get; }

    protected RuleBase(string ruleId, string name, RuleCategory category, ErrorSeverity severity)
    {
        RuleId = ruleId ?? throw new ArgumentNullException(nameof(ruleId));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Category = category;
        Severity = severity;
    }

    public abstract Task<ValidationResult> EvaluateAsync(object context, CancellationToken ct = default);

    protected static ValidationResult Violation(string ruleId, string message, ErrorSeverity severity)
    {
        return ValidationResult.Failure(new Error(ruleId, message, severity));
    }

    protected static ValidationResult Success() => ValidationResult.Success();
}