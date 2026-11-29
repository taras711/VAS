using VAS.Core.Entities;
using VAS.Core.Identity;

namespace VAS.IR;

/// <summary>
/// Logická architektonická hranice. Modul není složka ani soubor — je to architektonická entity.
/// </summary>
public sealed class Module : EntityBase
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public List<Artifact> Artifacts { get; } = new();

    public Module(EntityId id, string name) : base(id)
    {
        Name = name;
    }
}