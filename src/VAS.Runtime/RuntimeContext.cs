using VAS.Core.Identity;
using VAS.IR;

namespace VAS.Runtime;

/// <summary>
/// Výchozí implementace runtime kontextu.
/// </summary>
public class RuntimeContext : IRuntimeContext
{
    public Project? CurrentProject { get; private set; }
    public EntityId? ActiveContextId { get; private set; }

    public void SetProject(Project project) => CurrentProject = project;
    public void SetActiveContext(EntityId contextId) => ActiveContextId = contextId;
}