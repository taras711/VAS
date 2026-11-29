using System.Collections.Generic;

namespace VAS.Search;

/// <summary>
/// Výsledek hledání v architektuře.
/// </summary>
public sealed class SearchResult
{
    public string EntityId { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public double RelevanceScore { get; set; }
    public IReadOnlyList<string> Relationships { get; set; } = new List<string>();
    public IReadOnlyList<string> Actions { get; set; } = new List<string>();
    public IDictionary<string, string> Metadata { get; } = new Dictionary<string, string>();
}