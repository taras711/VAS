namespace VAS.Plugins;

/// <summary>
// Host pro správu pluginů — načítání, inicializace a vypínání.
/// </summary>
public interface IPluginHost
{
    Task LoadPluginAsync(IPlugin plugin, CancellationToken ct = default);
    Task UnloadPluginAsync(string pluginId, CancellationToken ct = default);
    IEnumerable<IPlugin> GetLoadedPlugins();
}