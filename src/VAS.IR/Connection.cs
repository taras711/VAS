using VAS.Core.Entities;
using VAS.Core.Identity;

namespace VAS.IR;

/// <summary>
/// </summary>
public sealed class Connection : EntityBase
{
    public EntityId SourceId { get; set; }
    public EntityId TargetId { get; set; }
    public string? Type { get; set; }

    public Connection(EntityId id, EntityId sourceId, EntityId targetId) : base(id)
    {
        SourceId = sourceId;
        TargetId = targetId;
    }
}