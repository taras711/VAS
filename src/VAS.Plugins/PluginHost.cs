namespace VAS.Plugins;

/// <summary>
/// Host pro správu pluginů — načítání, inicializace a vypínání.
/// Pluginy jsou načítány v izolovaném sandboxu a nemohou obejít Command System, Governance ani IR.
/// </summary>
public sealed class PluginHost : IPluginHost
{
    private readonly List<IPlugin> _plugins = new();
    private readonly List<PluginMetadata> _pluginMetadata = new();

    public Task LoadPluginAsync(IPlugin plugin, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (plugin is null)
            throw new ArgumentNullException(nameof(plugin));

        if (_plugins.Any(p => p.PluginId == plugin.PluginId))
            throw new InvalidOperationException($"Plugin s PluginId '{plugin.PluginId}' je již načten.");

        // Pokud plugin implementuje IPluginContract, validujeme kontrakt před inicializací
        if (plugin is IPluginContract contractPlugin)
        {
            if (_pluginMetadata.Any(m => m.PluginId == contractPlugin.Metadata.PluginId))
                throw new InvalidOperationException($"Plugin s PluginId '{contractPlugin.Metadata.PluginId}' je již načten.");

            _pluginMetadata.Add(contractPlugin.Metadata);
            _plugins.Add(plugin);
            return PluginSandbox.ExecuteAsync(async ct =>
            {
                await contractPlugin.ValidateContractAsync(ct);
                await contractPlugin.InitializeAsync(ct);
            }, contractPlugin.Metadata.PluginId, ct);
        }

        _plugins.Add(plugin);
        return plugin.InitializeAsync(ct);
    }

    public Task UnloadPluginAsync(string pluginId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var plugin = _plugins.FirstOrDefault(p => p.PluginId == pluginId);
        if (plugin is null)
            return Task.CompletedTask;

        _plugins.Remove(plugin);
        _pluginMetadata.RemoveAll(m => m.PluginId == pluginId);
        return plugin.ShutdownAsync(ct);
    }

    public IEnumerable<IPlugin> GetLoadedPlugins() => _plugins;

    public IEnumerable<PluginMetadata> GetLoadedPluginMetadata() => _pluginMetadata;
}