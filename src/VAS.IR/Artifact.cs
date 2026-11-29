using VAS.Core.Entities;
using VAS.Core.Identity;

namespace VAS.IR;

/// <summary>
/// Primární architektonická entita (např. Komponenta, Služba, Rozhraní).
/// Obsahuje uzly, symboly a reference. Soubor je jen fyzický kontejner pro export.
/// </summary>
public sealed class Artifact : EntityBase
{
    public string Name { get; set; }
    public string? Type { get; set; }
    public string? Description { get; set; }
    public List<Node> Nodes { get; } = new();
    public List<Symbol> Symbols { get; } = new();
    public List<Reference> References { get; } = new();
    public Metadata Metadata { get; } = new();

    public Artifact(EntityId id, string name) : base(id)
    {
        Name = name;
    }
}