using VAS.IR;

namespace VAS.Compiler;

/// <summary>
// Kompilátor — transformuje IR do výstupního zdrojového kódu (React, Vue, Angular, Svelte, TS…).
/// Kompilátory jsou cílově-specifické a fungují jako pluginy.
/// </summary>
public interface ICompiler
{
    string TargetFramework { get; }
    Task<CompilerResult> CompileAsync(Project project, CancellationToken ct = default);
}

/// <summary>// Výsledek kompilace.
/// </summary>
public sealed class CompilerResult
{
    public bool IsSuccess { get; set; }
    public List<string> OutputFiles { get; } = new();
    public List<string> Errors { get; } = new();
}