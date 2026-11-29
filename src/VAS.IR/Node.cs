using VAS.Core.Entities;
using VAS.Core.Identity;

namespace VAS.IR;

/// <summary>
/// Spustitelná nebo strukturální jednotka uvnitř Artifactu (UI, Logic, Type, Workflow, System uzel).
/// </summary>
public sealed class Node : EntityBase
{
    public string Name { get; set; }
    public string? Type { get; set; }
    public Dictionary<string, object> Properties { get; } = new();
    public List<Port> Inputs { get; } = new();
    public List<Port> Outputs { get; } = new();

    public Node(EntityId id, string name) : base(id)
    {
        Name = name;
    }
}

/// <summary>
/// Port uzlu pro vstupní nebo výstupní data / řízení.
/// </summary>
public sealed class Port
{
    public string Name { get; set; }
    public string? DataType { get; set; }
    public bool IsRequired { get; set; }

    public Port(string name, string? dataType = null, bool isRequired = false)
    {
        Name = name;
        DataType = dataType;
        IsRequired = isRequired;
    }
}