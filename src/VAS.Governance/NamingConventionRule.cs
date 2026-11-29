using System.Text.RegularExpressions;
using VAS.Core.Results;
using VAS.IR;

namespace VAS.Governance;

/// <summary>
/// Validuje, že názvy modulů a artifactů používají PascalCase dle specifikace 14_Governance_System.md — Naming Governance.
/// </summary>
public sealed class NamingConventionRule : RuleBase
{
    private static readonly Regex PascalCaseRegex = new(@"^[A-Z][a-zA-Z0-9]*$", RegexOptions.Compiled);

    public NamingConventionRule()
        : base("GOV-NAM-001", "Pascal Case Components", RuleCategory.Naming, ErrorSeverity.Warning)
    {
    }

    public override async Task<ValidationResult> EvaluateAsync(object context, CancellationToken ct = default)
    {
        if (context is not Project project)
            return Success();

        var violations = new List<string>();

        foreach (var module in project.Modules)
        {
            ct.ThrowIfCancellationRequested();
            if (!IsPascalCase(module.Name))
                violations.Add($"Modul '{module.Name}' není v PascalCase.");
        }

        foreach (var artifact in project.Artifacts)
        {
            ct.ThrowIfCancellationRequested();
            if (!IsPascalCase(artifact.Name))
                violations.Add($"Artifact '{artifact.Name}' není v PascalCase.");
        }

        if (violations.Any())
            return Violation(RuleId, string.Join(" ", violations), Severity);

        return Success();
    }

    private static bool IsPascalCase(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;
        return PascalCaseRegex.IsMatch(name);
    }
}