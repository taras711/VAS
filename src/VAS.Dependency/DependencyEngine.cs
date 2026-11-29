using VAS.Core.Identity;

namespace VAS.Dependency;

/// <summary>
/// Implementace dependency enginu — spravuje dependency grafy a detekuje cyklické závislosti.
/// </summary>
public sealed class DependencyEngine : IDependencyEngine
{
    private readonly DependencyGraph _graph = new();

    public void AddDependency(EntityId from, EntityId to)
    {
        _graph.AddEdge(from, to);
    }

    public Task<bool> HasCircularDependencyAsync(EntityId artifactId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var visited = new HashSet<EntityId>();
        return Task.FromResult(HasPathTo(artifactId, artifactId, visited));
    }

    public Task<IEnumerable<EntityId>> GetDependenciesAsync(EntityId artifactId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(_graph.GetDependencies(artifactId));
    }

    private bool HasPathTo(EntityId start, EntityId current, HashSet<EntityId> visited)
    {
        foreach (var dep in _graph.GetDependencies(current))
        {
            if (dep.Equals(start))
                return true;

            if (visited.Contains(dep))
                continue;

            visited.Add(dep);
            if (HasPathTo(start, dep, visited))
                return true;
        }

        return false;
    }
}