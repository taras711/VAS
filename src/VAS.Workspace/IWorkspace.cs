using VAS.IR;

namespace VAS.Workspace;

/// <summary>
// Workspace Layer — prezentační vrstva (navigace, pohledy, editory, grafy).
/// Nesmí obsahovat business logiku, komunikuje výhradně přes Application Layer.
/// </summary>
public interface IWorkspace
{
    Project? CurrentProject { get; }
    IView? ActiveView { get; }
    void OpenProject(Project project);
}

/// <summary>
// Vizuální pohled v Workspace.
/// </summary>
public interface IView
{
    string ViewId { get; }
    string Name { get; }
}