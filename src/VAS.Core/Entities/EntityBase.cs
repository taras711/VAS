using VAS.Core.Identity;

namespace VAS.Core.Entities;

/// <summary>
/// Základní implementace entity s automatickým nastavením CreatedAt a Provenance.
/// Provenance tracking je integrovaný do každé entity pro trasovatelnost původu a transformací.
/// </summary>
public abstract class EntityBase : IEntity
{
    public EntityId Id { get; protected set; }
    public DateTimeOffset CreatedAt { get; protected set; }
    public DateTimeOffset? ModifiedAt { get; protected set; }

    /// <summary>
    /// Provenance informace o původu entity.
    /// Každá entita může obsahovat Provenance Records pro traceability.
    /// </summary>
    public List<ProvenanceRecord> Provenance { get; protected set; } = new();

    protected EntityBase(EntityId id)
    {
        Id = id;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Přidá provenance záznam o původu entity.
    /// </summary>
    /// <param name="originType">Typ původu (User, Template, Import, Plugin atd.)</param>
    /// <param name="source">Zdroj provenance informace</param>
    /// <param name="metadata">Volitelné metadata</param>
    public void AddProvenance(string originType, string source, Dictionary<string, string>? metadata = null)
    {
        Provenance.Add(new ProvenanceRecord
        {
            ProvenanceId = Guid.NewGuid(),
            EntityId = Id,
            OriginType = originType,
            Source = source,
            Timestamp = DateTimeOffset.UtcNow,
            Metadata = metadata
        });
    }

    /// <summary>
    /// Označí entitu jako upravenou a aktualizuje ModifiedAt.
    /// </summary>
    public void MarkModified()
    {
        ModifiedAt = DateTimeOffset.UtcNow;
    }
}