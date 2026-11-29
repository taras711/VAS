using VAS.Core.Identity;

namespace VAS.Core.Entities;

/// <summary>
/// The smallest versionable unit representing a single change to an entity.
/// Every change is traceable, recoverable, and forms part of the version history.
/// </summary>
public class Change
{
    /// <summary>
    /// Unique identifier for this change.
    /// </summary>
    public Guid ChangeId { get; } = Guid.NewGuid();

    /// <summary>
    /// Timestamp when the change was made.
    /// </summary>
    public DateTimeOffset Timestamp { get; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// The entity that was changed.
    /// </summary>
    public EntityId EntityId { get; set; }

    /// <summary>
    /// Type of the entity that was changed (e.g., "Artifact", "Module", "Symbol").
    /// </summary>
    public string EntityType { get; set; } = "";

    /// <summary>
    /// The type of change (Create, Update, Delete, Move, Rename, etc.).
    /// </summary>
    public ChangeType ChangeType { get; set; }

    /// <summary>
    /// The origin of the change (User, Template, Import, Plugin, CommandSystem, etc.).
    /// </summary>
    public string OriginType { get; set; } = "";

    /// <summary>
    /// The source of the change (command ID, template name, import file, plugin ID, etc.).
    /// </summary>
    public string Source { get; set; } = "";

    /// <summary>
    /// Optional metadata about the change (affected properties, old/new values, etc.).
    /// </summary>
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>
    /// Unique identifier of the provenance record associated with this change.
    /// </summary>
    public Guid ProvenanceRecordId { get; set; }

    /// <summary>
    /// Creates a new Change instance for tracking entity modifications.
    /// </summary>
    /// <param name="entityId">ID of the entity being changed</param>
    /// <param name="entityType">Type of the entity</param>
    /// <param name="changeType">Type of change (Create, Update, Delete, etc.)</param>
    /// <param name="originType">Origin of the change (User, Template, Import, Plugin, CommandSystem)</param>
    /// <param name="source">Source of the change (command, template, import file, plugin)</param>
    /// <param name="metadata">Optional metadata about the change</param>
    public Change(EntityId entityId, string entityType, ChangeType changeType, string originType, string source, Dictionary<string, string>? metadata = null)
    {
        EntityId = entityId;
        EntityType = entityType;
        ChangeType = changeType;
        OriginType = originType;
        Source = source;
        Metadata = metadata;
    }
}

/// <summary>
/// Enumeration of possible change types in the versioning system.
/// </summary>
public enum ChangeType
{
    /// <summary>
    /// Entity was created.
    /// </summary>
    Create,

    /// <summary>
    /// Entity was updated/modified.
    /// </summary>
    Update,

    /// <summary>
    /// Entity was deleted.
    /// </summary>
    Delete,

    /// <summary>
    /// Entity or component was moved.
    /// </summary>
    Move,

    /// <summary>
    /// Entity or component was renamed.
    /// </summary>
    Rename,

    /// <summary>
    /// Rule was attached/detached.
    /// </summary>
    AttachRule,

    /// <summary>
    /// Rule was removed.
    /// </summary>
    RemoveRule,

    /// <summary>
    /// Node was connected/disconnected.
    /// </summary>
    Connect,

    /// <summary>
    /// Node was disconnected.
    /// </summary>
    Disconnect,

    /// <summary>
    /// Entity was imported from external source.
    /// </summary>
    Import,

    /// <summary>
    /// Entity was exported to external source.
    /// </summary>
    Export,

    /// <summary>
    /// Entity was refactored/ restructured.
    /// </summary>
    Refactor,

    /// <summary>
    /// Custom change type.
    /// </summary>
    Custom
}