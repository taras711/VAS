namespace VAS.Plugins;

/// <summary>
// Základní kontrakt pro pluginy (importery, kompilátory, šablony, rule packy, validátory, node typy…).
/// Jádro zůstává minimální; funkcionalita se přidává skrze pluginy.
/// </summary>
public interface IPlugin
{
    string PluginId { get; }
    string Name { get; }
    string Version { get; }
    Task InitializeAsync(CancellationToken ct = default);
    Task ShutdownAsync(CancellationToken ct = default);
}