using System.Collections.Generic;
using System.Linq;
using VAS.Core.Results;
using VAS.IR;

namespace VAS.Governance;

/// <summary>
/// Validuje, že v projektu neexistují cyklické závislosti mezi artifacty.
/// Dle specifikace 14_Governance_System.md — Dependency Governance: "Cycles".
/// </summary>
public sealed class NoCircularDependenciesRule : RuleBase
{
    public NoCircularDependenciesRule()
        : base("GOV-DEP-001", "No Circular Dependencies", RuleCategory.Dependency, ErrorSeverity.Error)
    {
    }

    public override async Task<ValidationResult> EvaluateAsync(object context, CancellationToken ct = default)
    {
        if (context is not Project project)
            return Success();

        // Sestavit adjacency list z referencí mezi artifacty
        var artifactIds = project.Artifacts.Select(a => a.Id.Value).ToHashSet();
        var adjacency = new Dictionary<Guid, List<Guid>>();
        foreach (var artifact in project.Artifacts)
        {
            adjacency[artifact.Id.Value] = new List<Guid>();
        }

        foreach (var reference in project.Connections)
        {
            if (artifactIds.Contains(reference.SourceId.Value) && artifactIds.Contains(reference.TargetId.Value))
            {
                adjacency.TryGetValue(reference.SourceId.Value, out var targets);
                if (targets != null && !targets.Contains(reference.TargetId.Value))
                    targets.Add(reference.TargetId.Value);
            }
        }

        // DFS detekce cyklů
        var visited = new HashSet<Guid>();
        var stack = new HashSet<Guid>();
        var cyclePath = new List<Guid>();

        foreach (var artifact in project.Artifacts)
        {
            ct.ThrowIfCancellationRequested();
            if (!visited.Contains(artifact.Id.Value))
            {
                if (HasCycle(artifact.Id.Value, adjacency, visited, stack, cyclePath))
                {
                    var cycleNames = cyclePath.Select(id =>
                    {
                        var a = project.Artifacts.FirstOrDefault(x => x.Id.Value == id);
                        return a?.Name ?? id.ToString();
                    });
                    return Violation(RuleId,
                        $"Cyklická závislost detekována: {string.Join(" -> ", cycleNames)}",
                        Severity);
                }
            }
        }

        return Success();
    }

    private static bool HasCycle(Guid node, Dictionary<Guid, List<Guid>> adjacency,
        HashSet<Guid> visited, HashSet<Guid> stack, List<Guid> cyclePath)
    {
        visited.Add(node);
        stack.Add(node);
        cyclePath.Add(node);

        if (adjacency.TryGetValue(node, out var neighbors))
        {
            foreach (var neighbor in neighbors)
            {
                if (!visited.Contains(neighbor))
                {
                    if (HasCycle(neighbor, adjacency, visited, stack, cyclePath))
                        return true;
                }
                else if (stack.Contains(neighbor))
                {
                    cyclePath.Add(neighbor);
                    return true;
                }
            }
        }

        stack.Remove(node);
        cyclePath.RemoveAt(cyclePath.Count - 1);
        return false;
    }
}