using VAS.Core.Entities;
using VAS.Core.Identity;

namespace VAS.IR;

/// <summary>
/// Vztah mezi dvěma entitami (např. Artifact A dépenduje na Artifactu B).
/// Ukládá se jako grafová vazba, nikoli jako textový import.
/// </summary>
public sealed class Reference : EntityBase
{
    public EntityId SourceId { get; set; }
    public EntityId TargetId { get; set; }
    public string? Type { get; set; }

    public Reference(EntityId id, EntityId sourceId, EntityId targetId) : base(id)
    {
        SourceId = sourceId;
        TargetId = targetId;
    }
}