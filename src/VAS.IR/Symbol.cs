using VAS.Core.Entities;
using VAS.Core.Identity;

namespace VAS.IR;

/// <summary>
/// Univerzální adresace a reference — symbol v kontextu artifactu nebo projektu.
/// </summary>
public sealed class Symbol : EntityBase
{
    public string Name { get; set; }
    public string? QualifiedName { get; set; }
    public EntityId? ContainerId { get; set; }
    public string? Kind { get; set; }
    public Metadata Metadata { get; } = new();

    public Symbol(EntityId id, string name) : base(id)
    {
        Name = name;
    }
}