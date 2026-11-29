using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace VAS.Plugins;

/// <summary>
/// Rozšířený kontrakt pluginu dle specifikace 30_Plugin_Contract.md.
/// Kromě základního IPlugin přidává metadata, schopnosti a oprávnění.
/// Plugin nemůže obejít Command System, Governance ani IR.
/// </summary>
public interface IPluginContract : IPlugin
{
    PluginMetadata Metadata { get; }
    IEnumerable<Capability> Capabilities { get; }
    IEnumerable<Permission> Permissions { get; }
    Task ValidateContractAsync(CancellationToken ct = default);
}