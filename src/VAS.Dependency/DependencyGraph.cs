using VAS.Core.Identity;

namespace VAS.Dependency;

/// <summary>
// V paměti uložený dependency graf pro artifacty a symboly.
/// </summary>
public class DependencyGraph
{
    private readonly Dictionary<EntityId, HashSet<EntityId>> _edges = new();

    public void AddEdge(EntityId from, EntityId to)
    {
        if (!_edges.ContainsKey(from))
            _edges[from] = new HashSet<EntityId>();
        _edges[from].Add(to);
    }

    public IEnumerable<EntityId> GetDependencies(EntityId from)
    {
        return _edges.TryGetValue(from, out var deps) ? deps : Enumerable.Empty<EntityId>();
    }
}