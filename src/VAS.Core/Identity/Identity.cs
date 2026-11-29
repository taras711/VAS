namespace VAS.Core.Identity;

/// <summary>
/// Továrna pro generování identit entit.
/// </summary>
public static class Identity
{
    public static EntityId NewEntityId() => EntityId.New();
}