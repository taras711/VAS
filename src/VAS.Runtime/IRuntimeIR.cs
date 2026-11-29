using VAS.IR;

namespace VAS.Runtime;

/// <summary>
/// Aktivní in-memory model IR (Runtime IR). Všichni čtenáři a zapisovatelé pracují proti této instanci.
/// </summary>
public interface IRuntimeIR
{
    Project Project { get; }
    void LoadProject(Project project);
    Project Clone();
}