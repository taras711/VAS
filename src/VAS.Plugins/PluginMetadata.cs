using System.Collections.Generic;

namespace VAS.Plugins;

/// <summary>
/// Metadata pluginu dle specifikace 30_Plugin_Contract.md — Sekce 4.
/// Každý plugin musí exposeovat tento metadata objekt.
/// </summary>
public class PluginMetadata
{
    public string PluginId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = "1.0.0";
    public string Author { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string MinVASVersion { get; set; } = "1.0.0";
    public List<string> Capabilities { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
    public List<string> Dependencies { get; set; } = new();
}