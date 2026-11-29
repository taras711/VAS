using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace VAS.Core
{
    /// <summary>
    /// Search engine for discovering and navigating architecture entities.
    /// </summary>
    public class SearchEngine
    {
        /// <summary>
        /// Searches for entities matching the given query.
        /// </summary>
        /// <param name="query">The search query string.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A task that completes to an enumerable of search results.</returns>
        public virtual Task<IEnumerable<SearchResult>> SearchAsync(string query, CancellationToken cancellationToken = default)
        {
            // Default implementation returns empty results
            return Task.FromResult(Enumerable.Empty<SearchResult>());
        }

        /// <summary>
        /// Gets an entity by its identifier.
        /// </summary>
        /// <param name="id">The entity identifier.</param>
        /// <returns>The search result if found, otherwise null.</returns>
        public virtual SearchResult? GetById(string id)
        {
            return null;
        }

        /// <summary>
        /// Searches for entities by type.
        /// </summary>
        /// <param name="entityType">The entity type to search for.</param>
        /// <returns>An enumerable of search results.</returns>
        public virtual IEnumerable<SearchResult> SearchByType(string entityType)
        {
            return Enumerable.Empty<SearchResult>();
        }
    }

    /// <summary>
    /// Represents a search result containing information about a discovered entity.
    /// </summary>
    public class SearchResult
    {
        /// <summary>
        /// Gets or sets the entity type.
        /// </summary>
        public string EntityType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the entity name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the entity description.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the relevance score (0.0 to 1.0).
        /// </summary>
        public double RelevanceScore { get; set; }
    }
}