using VAS.IR;

namespace VAS.Workspace;

/// <summary>
/// Výchozí implementace pracovního prostoru (Workspace Layer).
/// Drží aktuálně otevřený projekt, aktivní pohled a správce perspektiv, kontextů, pohledů a toolsetů.
/// </summary>
public sealed class Workspace : IWorkspace
{
    public Project? CurrentProject { get; private set; }
    public IView? ActiveView { get; private set; }

    /// <summary>Správce perspektiv.</summary>
    public PerspectiveManager PerspectiveManager { get; } = new();

    /// <summary>Správce kontextů.</summary>
    public ContextManager ContextManager { get; } = new();

    /// <summary>Správce pohledů.</summary>
    public ViewManager ViewManager { get; } = new();

    /// <summary>Správce toolsetů.</summary>
    public ToolsetManager ToolsetManager { get; } = new();

    public void OpenProject(Project project)
    {
        CurrentProject = project ?? throw new ArgumentNullException(nameof(project));
        ActiveView = null;
    }
}