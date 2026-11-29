using VAS.Core.Identity;

namespace VAS.Core.Entities;

/// <summary>
/// Provenance Record - obsahuje informaci o původu entity.
/// Každý Provenance Record zaznamenává odkud entity pochází, kdo ji vytvořil a kdy.
/// </summary>
public class ProvenanceRecord
{
    /// <summary>
    /// Unikátní ID provenance záznamu.
    /// </summary>
    public Guid ProvenanceId { get; set; }

    /// <summary>
    /// ID entity, ke které záznam patří.
    /// </summary>
    public EntityId EntityId { get; set; }

    /// <summary>
    /// Typ původu (User, Template, Import, Plugin, Migration atd.).
    /// </summary>
    public string OriginType { get; set; }

    /// <summary>
    /// Zdroj provenance informace (název souboru, plugin ID, template name atd.).
    /// </summary>
    public string Source { get; set; }

    /// <summary>
    /// Časové razitko vytvoření provenance záznamu.
    /// </summary>
    public DateTimeOffset Timestamp { get; set; }

    /// <summary>
    /// Volitelná metadata k provenance záznamu.
    /// </summary>
    public Dictionary<string, string>? Metadata { get; set; }
}