using VAS.Core.Identity;

namespace VAS.Dependency;

/// <summary>
// Dependency Engine — spravuje dependency grafy, detekuje cyklické závislosti.
// Vztahy jsou first-class entity, nikoli textové importy.
/// </summary>
public interface IDependencyEngine
{
    Task<bool> HasCircularDependencyAsync(EntityId artifactId, CancellationToken ct = default);
    Task<IEnumerable<EntityId>> GetDependenciesAsync(EntityId artifactId, CancellationToken ct = default);
}