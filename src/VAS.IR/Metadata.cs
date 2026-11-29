namespace VAS.IR;

/// <summary>
/// Metadata každé entity IR: popisky, tagy, anotace, zdrojové mapování.
/// </summary>
public sealed class Metadata
{
    public Dictionary<string, string> Tags { get; } = new();
    public Dictionary<string, object> Annotations { get; } = new();
    public string? Description { get; set; }
}