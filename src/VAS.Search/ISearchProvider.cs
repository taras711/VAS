using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace VAS.Search;

/// <summary>
/// Rozhraní pro search providery. Pluginy mohou registrovat vlastní search providery.
/// </summary>
public interface ISearchProvider
{
    string ProviderId { get; }
    string Name { get; }
    IEnumerable<string> SupportedEntityTypes { get; }
    Task<IEnumerable<SearchResult>> SearchAsync(string query, CancellationToken ct = default);
}