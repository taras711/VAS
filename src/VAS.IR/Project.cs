using VAS.Core.Entities;
using VAS.Core.Identity;

namespace VAS.IR;

/// <summary>
/// Kořenová entita Interní Reprezentace. Obsahuje všechny moduly, artifacty, symboly, spojení a pravidla.
/// </summary>
public sealed class Project : EntityBase
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public List<Module> Modules { get; } = new();
    public List<Artifact> Artifacts { get; } = new();
    public List<Symbol> Symbols { get; } = new();
    public List<Connection> Connections { get; } = new();
    public List<Rule> Rules { get; } = new();
    public Metadata Metadata { get; } = new();

    public Project(EntityId id, string name) : base(id)
    {
        Name = name;
    }
}