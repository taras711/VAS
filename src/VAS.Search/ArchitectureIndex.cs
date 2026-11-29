using System.Collections.Generic;
using System.Linq;

namespace VAS.Search;

/// <summary>
/// Architekturální index entit pro rychlé vyhledávání.
/// Indexy jsou odvozené z Runtime IR a jsou obnovitelné.
/// </summary>
public class ArchitectureIndex
{
    private readonly Dictionary<string, List<SearchResult>> _indexByType = new();
    private readonly Dictionary<string, SearchResult> _indexById = new();

    public void Index(SearchResult result)
    {
        if (result == null) throw new System.ArgumentNullException(nameof(result));

        if (!_indexByType.TryGetValue(result.EntityType, out var list))
        {
            list = new List<SearchResult>();
            _indexByType[result.EntityType] = list;
        }
        list.Add(result);
        _indexById[result.EntityId] = result;
    }

    public void Clear()
    {
        _indexByType.Clear();
        _indexById.Clear();
    }

    public IEnumerable<SearchResult> SearchByType(string entityType)
    {
        return _indexByType.TryGetValue(entityType, out var list)
            ? list
            : Enumerable.Empty<SearchResult>();
    }

    public SearchResult? GetById(string entityId)
    {
        return _indexById.TryGetValue(entityId, out var result) ? result : null;
    }

    public IEnumerable<SearchResult> GetAll() => _indexById.Values;

    public int Count => _indexById.Count;
}