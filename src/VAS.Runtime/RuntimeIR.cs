using VAS.IR;

namespace VAS.Runtime;

/// <summary>
/// Výchozí in-memory Runtime IR. Pro účely prototypu obsahuje přímý odkaz na projekt.
/// </summary>
public class RuntimeIR : IRuntimeIR
{
    public Project Project { get; private set; } = null!;

    public void LoadProject(Project project) => Project = project;

    public Project Clone()
    {
        // Placeholder pro hluboký klon IR (doplní se podle specifikace).
        return Project;
    }
}