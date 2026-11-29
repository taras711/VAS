using VAS.Core.Identity;
using VAS.IR;

namespace VAS.Runtime;

/// <summary>
/// Runtime kontext — drží aktuální projekt a aktivní kontext (např. otevřený artifact).
/// Sdílen mezi Application Layer, Workspace a CCL.
/// </summary>
public interface IRuntimeContext
{
    Project? CurrentProject { get; }
    EntityId? ActiveContextId { get; }
    void SetProject(Project project);
    void SetActiveContext(EntityId contextId);
}