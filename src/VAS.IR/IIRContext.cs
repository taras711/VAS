namespace VAS.IR;

/// <summary>
/// Kontext pro přístup k aktuálnímu projektu v IR.
/// </summary>
public interface IIRContext
{
    Project? CurrentProject { get; }
    void SetProject(Project project);
}