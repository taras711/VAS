using System.Linq;
using VAS.Core.Results;
using VAS.IR;

namespace VAS.Governance;

/// <summary>
/// Validuje, že UI vrstva nemá přímý přístup k infrastrukturním artifactům.
/// Dle specifikace 14_Governance_System.md — Architecture Governance: "Layer Boundaries".
/// </summary>
public sealed class NoUiToInfrastructureRule : RuleBase
{
    public NoUiToInfrastructureRule()
        : base("GOV-ARCH-001", "No UI To Infrastructure Access", RuleCategory.Architecture, ErrorSeverity.Error)
    {
    }

    public override async Task<ValidationResult> EvaluateAsync(object context, CancellationToken ct = default)
    {
        if (context is not Project project)
            return Success();

        var uiArtifacts = project.Artifacts.Where(a => IsUiArtifact(a)).ToList();
        var infrastructureArtifacts = project.Artifacts.Where(a => IsInfrastructureArtifact(a)).ToList();
        var infrastructureIds = infrastructureArtifacts.Select(a => a.Id.Value).ToHashSet();

        var violations = new List<string>();

        foreach (var uiArtifact in uiArtifacts)
        {
            ct.ThrowIfCancellationRequested();
            foreach (var reference in project.Connections.Where(r => r.SourceId.Value == uiArtifact.Id.Value))
            {
                if (infrastructureIds.Contains(reference.TargetId.Value))
                {
                    var target = infrastructureArtifacts.FirstOrDefault(a => a.Id.Value == reference.TargetId.Value);
                    violations.Add($"UI artifact '{uiArtifact.Name}' má přímý přístup k infrastrukturnímu artifactu '{target?.Name ?? reference.TargetId.ToString()}'.");
                }
            }
        }

        if (violations.Any())
            return Violation(RuleId, string.Join(" ", violations), Severity);

        return Success();
    }

    private static bool IsUiArtifact(Artifact artifact)
    {
        var name = (artifact.Name ?? string.Empty).ToLowerInvariant();
        return name.Contains("ui") || name.Contains("view") || name.Contains("screen") ||
               name.Contains("page") || name.Contains("component");
    }

    private static bool IsInfrastructureArtifact(Artifact artifact)
    {
        var name = (artifact.Name ?? string.Empty).ToLowerInvariant();
        return name.Contains("infrastructure") || name.Contains("infra") ||
               name.Contains("repository") || name.Contains("db") || name.Contains("database");
    }
}