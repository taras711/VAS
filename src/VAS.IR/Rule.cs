using VAS.Core.Entities;
using VAS.Core.Identity;

namespace VAS.IR;

/// <summary>
/// Governance pravidlo svázané s projektem. Posuzuje integritu a kompatibilitu architektury.
/// </summary>
public sealed class Rule : EntityBase
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public bool IsEnabled { get; set; } = true;

    public Rule(EntityId id, string name) : base(id)
    {
        Name = name;
    }
}