using System.Text.Json;
using VAS.IR;
using VAS.Plugins;

namespace VAS.Import;

/// <summary>
/// Abstraktní základ pro všechny importery dle specifikace 19_Import_System.md.
/// Importery rekonstruují architekturu z externích zdrojů do IR.
/// Všechny importery jsou zugleich pluginy (IPlugin).
/// </summary>
public abstract class ImporterBase : IImporter, IPlugin
{
    public abstract string PluginId { get; }
    public abstract string Name { get; }
    public abstract string Version { get; }
    public abstract string[] SupportedExtensions { get; }

    public virtual Task InitializeAsync(CancellationToken ct = default) => Task.CompletedTask;
    public virtual Task ShutdownAsync(CancellationToken ct = default) => Task.CompletedTask;

    public abstract Task<Project> ImportAsync(string filePath, CancellationToken ct = default);

    protected static ImportResult SuccessResult(Project project)
    {
        return new ImportResult
        {
            IsSuccess = true,
            Project = project
        };
    }

    protected static ImportResult FailureResult(params string[] errors)
    {
        var result = new ImportResult { IsSuccess = false };
        result.Errors.AddRange(errors);
        return result;
    }

    protected static T? DeserializeFromJson<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json);
    }
}