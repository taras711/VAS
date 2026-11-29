using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using VAS.IR;

namespace VAS.Search;

/// <summary>
/// Hlavní vyhledávací engine platformy VAS. Prohledává architekturu (Runtime IR),
/// nikoli souborový systém. Poskytuje descubrimiento, navigaci a analýzu architektury.
/// </summary>
public sealed class SearchEngine
{
    private readonly ArchitectureIndex _index = new();
    private readonly List<ISearchProvider> _providers = new();

    public ArchitectureIndex Index => _index;

    public void RegisterProvider(ISearchProvider provider)
    {
        if (provider == null) throw new ArgumentNullException(nameof(provider));
        _providers.Add(provider);
    }

    public void IndexProject(Project project)
    {
        if (project == null) throw new ArgumentNullException(nameof(project));

        _index.Index(new SearchResult
        {
            EntityId = project.Id.ToString(),
            EntityType = "Project",
            Name = project.Name,
            Description = project.Description,
            RelevanceScore = 1.0
        });

        foreach (var module in project.Modules)
        {
            _index.Index(new SearchResult
            {
                EntityId = module.Id.ToString(),
                EntityType = "Module",
                Name = module.Name,
                RelevanceScore = 0.9
            });
        }

        foreach (var artifact in project.Artifacts)
        {
            _index.Index(new SearchResult
            {
                EntityId = artifact.Id.ToString(),
                EntityType = "Artifact",
                Name = artifact.Name,
                Description = artifact.Description,
                RelevanceScore = 0.95
            });
        }

        foreach (var symbol in project.Symbols)
        {
            _index.Index(new SearchResult
            {
                EntityId = symbol.Id.ToString(),
                EntityType = "Symbol",
                Name = symbol.Name,
                RelevanceScore = 0.8
            });
        }

        foreach (var connection in project.Connections)
        {
            _index.Index(new SearchResult
            {
                EntityId = connection.Id.ToString(),
                EntityType = "Connection",
                Name = connection.Type ?? "Connection",
                RelevanceScore = 0.7
            });
        }

        foreach (var rule in project.Rules)
        {
            _index.Index(new SearchResult
            {
                EntityId = rule.Id.ToString(),
                EntityType = "Rule",
                Name = rule.Name,
                RelevanceScore = 0.85
            });
        }
    }

    public async Task<IEnumerable<SearchResult>> SearchAsync(string query, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Enumerable.Empty<SearchResult>();

        var results = new List<SearchResult>();
        var queryLower = query.ToLowerInvariant();

        foreach (var result in _index.GetAll())
        {
            ct.ThrowIfCancellationRequested();
            if (result.Name.ToLowerInvariant().Contains(queryLower) ||
                (result.Description != null && result.Description.ToLowerInvariant().Contains(queryLower)) ||
                result.EntityType.ToLowerInvariant().Contains(queryLower))
            {
                results.Add(result);
            }
        }

        foreach (var provider in _providers)
        {
            ct.ThrowIfCancellationRequested();
            var providerResults = await provider.SearchAsync(query, ct);
            results.AddRange(providerResults);
        }

        return results
            .GroupBy(r => r.EntityId)
            .Select(g => g.OrderByDescending(r => r.RelevanceScore).First())
            .OrderByDescending(r => r.RelevanceScore)
            .ToList();
    }

    public IEnumerable<SearchResult> SearchByType(string entityType) =>
        _index.SearchByType(entityType);

    public SearchResult? GetById(string entityId) =>
        _index.GetById(entityId);

    public int IndexedCount => _index.Count;
}