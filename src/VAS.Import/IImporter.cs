using VAS.IR;

namespace VAS.Import;

/// <summary>
// Importer — rekonstruuje Interní Reprezentaci ze zdrojových kódů (TS, TSX, JS, JSX, Vue…).
// Importery nikdy přímo nemodifikují generované soubory, pouze zapisují do IR přes Command System.
/// </summary>
public interface IImporter
{
    string[] SupportedExtensions { get; }
    Task<Project> ImportAsync(string filePath, CancellationToken ct = default);
}

/// <summary>
// Výsledek importu.
/// </summary>
public sealed class ImportResult
{
    public bool IsSuccess { get; set; }
    public Project? Project { get; set; }
    public List<string> Errors { get; } = new();
}