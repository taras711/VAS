using System.Text.Json;
using VAS.IR;
using VAS.Plugins;

namespace VAS.Compiler;

/// <summary>
/// Abstraktní základ pro všechny kompilátory dle specifikace 17_Compiler_System.md.
/// Kompilátory spotřebovávají IR, nikdy jej nemodifikují, a produkují výstupní soubory.
/// Všechny kompilátory jsou zugleich pluginy (IPlugin).
/// </summary>
public abstract class CompilerBase : ICompiler, IPlugin
{
    public abstract string CompilerId { get; }
    public string PluginId => CompilerId;
    public abstract string Name { get; }
    public abstract string Version { get; }
    public abstract string TargetFramework { get; }

    public virtual Task InitializeAsync(CancellationToken ct = default) => Task.CompletedTask;
    public virtual Task ShutdownAsync(CancellationToken ct = default) => Task.CompletedTask;

    public abstract Task<CompilerResult> CompileAsync(Project project, CancellationToken ct = default);

    protected static CompilerResult SuccessResult(IEnumerable<string> outputFiles)
    {
        var result = new CompilerResult { IsSuccess = true };
        result.OutputFiles.AddRange(outputFiles);
        return result;
    }

    protected static CompilerResult FailureResult(params string[] errors)
    {
        var result = new CompilerResult { IsSuccess = false };
        result.Errors.AddRange(errors);
        return result;
    }

    protected static string SerializeToJson(object value, bool indented = true)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = indented,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
        return JsonSerializer.Serialize(value, options);
    }
}